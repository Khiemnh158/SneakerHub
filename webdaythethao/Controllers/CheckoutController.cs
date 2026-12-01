using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
using webdaythethao.Services;
using webdaythethao.ViewModels;

namespace webdaythethao.Controllers;

public class CheckoutController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly ICartService cart;
    private readonly IShippingService shipping;

    public CheckoutController(ApplicationDbContext db, ICartService cart, IShippingService shipping)
    {
        this.db = db;
        this.cart = cart;
        this.shipping = shipping;
    }

    [HttpGet]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Index()
    {
        var summary = await cart.GetSummaryAsync();
        if (summary.Cart.Items.Count == 0) return RedirectToAction("Index", "Cart");

        var model = new CheckoutViewModel { Summary = summary };
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var customerId))
        {
            var customer = await db.Customers.Include(x => x.Addresses).FirstAsync(x => x.Id == customerId);
            model.SavedAddresses = customer.Addresses.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Id).ToList();
            var address = model.SavedAddresses.FirstOrDefault();
            model.ReceiverName = address?.ReceiverName ?? customer.FullName;
            model.Phone = address?.Phone ?? customer.Phone;
            model.Email = customer.Email;
            if (address != null)
            {
                model.Street = address.Street;
                model.Ward = address.Ward;
                model.District = address.District;
                model.Province = address.Province;
                ApplyShipping(summary, model.Province, model.District);
            }
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EstimateShipping(string? province, string? district)
    {
        var summary = await cart.GetSummaryAsync();
        var afterDiscount = Math.Max(0, summary.Subtotal - summary.Discount);
        var estimate = shipping.Estimate(province, district, afterDiscount);
        return Json(new
        {
            distanceKm = estimate.DistanceKm,
            fee = estimate.Fee,
            isFree = estimate.IsFree,
            message = estimate.Message,
            total = afterDiscount + estimate.Fee
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        var summary = await cart.GetSummaryAsync();
        ApplyShipping(summary, model.Province, model.District);
        model.Summary = summary;
        int? customerId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
        if (customerId.HasValue)
            model.SavedAddresses = await db.Addresses.Where(a => a.CustomerId == customerId.Value).OrderByDescending(a => a.IsDefault).ThenByDescending(a => a.Id).ToListAsync();

        if (summary.Cart.Items.Count == 0) ModelState.AddModelError("", "Giỏ hàng đang trống.");
        if (!Enum.IsDefined(model.PaymentMethod)) ModelState.AddModelError(nameof(model.PaymentMethod), "Phương thức thanh toán không hợp lệ.");
        if (!ModelState.IsValid) return View(model);

        foreach (var item in summary.Cart.Items)
        {
            if (!item.ProductVariant.Product.IsActive)
            {
                ModelState.AddModelError("", $"{item.ProductVariant.Product.Name} đã ngừng bán. Vui lòng bỏ sản phẩm này khỏi giỏ trước khi thanh toán.");
                return View(model);
            }
            if (item.Quantity > item.ProductVariant.StockQuantity)
            {
                ModelState.AddModelError("", $"{item.ProductVariant.Product.Name} - size {item.ProductVariant.Size} không đủ tồn kho.");
                return View(model);
            }
        }

        var order = new Order
        {
            OrderCode = $"SH{DateTime.Now:yyMMddHHmm}{Random.Shared.Next(10, 99)}",
            CustomerId = customerId,
            ReceiverName = model.ReceiverName.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email?.Trim(),
            ShippingAddress = $"{model.Street}, {model.Ward}, {model.District}, {model.Province}",
            Note = model.Note,
            PaymentMethod = model.PaymentMethod,
            VoucherCode = summary.Cart.AppliedVoucherCode,
            Subtotal = summary.Subtotal,
            DiscountAmount = summary.Discount,
            ShippingFee = summary.ShippingFee,
            TotalAmount = summary.Total
        };

        foreach (var item in summary.Cart.Items)
        {
            var product = item.ProductVariant.Product;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductVariantId = item.ProductVariantId,
                ProductName = product.Name,
                VariantText = $"{item.ProductVariant.ColorName} / Size {item.ProductVariant.Size}",
                ImageUrl = product.Images.OrderBy(x => x.DisplayOrder).FirstOrDefault(x => x.ColorName == item.ProductVariant.ColorName)?.ImageUrl
                           ?? product.Images.FirstOrDefault()?.ImageUrl ?? "",
                UnitPrice = product.CurrentPrice + item.ProductVariant.ExtraPrice,
                Quantity = item.Quantity
            });
            item.ProductVariant.StockQuantity -= item.Quantity;
        }

        if (customerId.HasValue && model.SaveAddress)
        {
            var anyAddress = await db.Addresses.AnyAsync(a => a.CustomerId == customerId.Value);
            db.Addresses.Add(new Address
            {
                CustomerId = customerId.Value,
                ReceiverName = model.ReceiverName.Trim(),
                Phone = model.Phone.Trim(),
                Street = model.Street.Trim(),
                Ward = model.Ward.Trim(),
                District = model.District.Trim(),
                Province = model.Province.Trim(),
                IsDefault = !anyAddress
            });
        }

        if (!string.IsNullOrWhiteSpace(summary.Cart.AppliedVoucherCode))
        {
            var voucher = await db.Vouchers.FirstOrDefaultAsync(x => x.Code == summary.Cart.AppliedVoucherCode);
            if (voucher != null) voucher.UsedCount++;
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await cart.ClearAsync();
        return RedirectToAction(nameof(Success), new { code = order.OrderCode });
    }

    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Success(string code)
    {
        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = await db.Orders.Include(x => x.Items).FirstOrDefaultAsync(x => x.OrderCode == code && x.CustomerId == customerId);
        return order == null ? NotFound() : View(order);
    }

    private void ApplyShipping(CartSummaryViewModel summary, string? province, string? district)
    {
        var afterDiscount = Math.Max(0, summary.Subtotal - summary.Discount);
        var estimate = shipping.Estimate(province, district, afterDiscount);
        summary.ShippingFee = estimate.Fee;
        summary.ShippingDistanceKm = estimate.DistanceKm;
        summary.ShippingCalculated = true;
        summary.ShippingMessage = estimate.Message;
        summary.Total = afterDiscount + estimate.Fee;
    }
}
