using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
using webdaythethao.Services;
using webdaythethao.ViewModels;

namespace webdaythethao.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly ICartService cart;
    private readonly PasswordHasher<Customer> hasher = new();

    public AccountController(ApplicationDbContext db, ICartService cart)
    {
        this.db = db;
        this.cart = cart;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var email = m.Email.Trim().ToLowerInvariant();
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Email == email && x.IsActive);
        if (c == null || hasher.VerifyHashedPassword(c, c.PasswordHash, m.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(m);
        }

        await SignIn(c, m.RememberMe);
        await cart.MergeGuestCartToCustomerAsync(c.Id);
        return !string.IsNullOrWhiteSpace(m.ReturnUrl) && Url.IsLocalUrl(m.ReturnUrl)
            ? Redirect(m.ReturnUrl)
            : RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null) => View(new RegisterViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var email = m.Email.Trim().ToLowerInvariant();
        if (await db.Customers.AnyAsync(x => x.Email == email))
        {
            ModelState.AddModelError(nameof(m.Email), "Email này đã được sử dụng.");
            return View(m);
        }

        var c = new Customer { FullName = m.FullName.Trim(), Email = email, Phone = m.Phone.Trim() };
        c.PasswordHash = hasher.HashPassword(c, m.Password);
        db.Customers.Add(c);
        await db.SaveChangesAsync();
        await SignIn(c, true);
        await cart.MergeGuestCartToCustomerAsync(c.Id);
        TempData["Success"] = "Đăng ký thành công. Chào mừng bạn đến SneakerHub!";
        return !string.IsNullOrWhiteSpace(m.ReturnUrl) && Url.IsLocalUrl(m.ReturnUrl)
            ? Redirect(m.ReturnUrl)
            : RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var id = CustomerId;
        return View(await db.Customers.Include(c => c.Addresses).FirstAsync(c => c.Id == id));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel m)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ họ tên và số điện thoại.";
            return RedirectToAction(nameof(Profile));
        }

        var c = await db.Customers.FindAsync(CustomerId);
        if (c == null) return NotFound();
        c.FullName = m.FullName.Trim();
        c.Phone = m.Phone.Trim();
        await db.SaveChangesAsync();
        await SignIn(c, true);
        TempData["Success"] = "Đã cập nhật thông tin cá nhân.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Addresses()
    {
        var customer = await db.Customers.Include(c => c.Addresses).FirstAsync(c => c.Id == CustomerId);
        return View(customer);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAddress(AddressViewModel m)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ thông tin địa chỉ.";
            return RedirectToAction(nameof(Addresses));
        }

        var existing = await db.Addresses.Where(a => a.CustomerId == CustomerId).ToListAsync();
        if (m.IsDefault || existing.Count == 0)
            foreach (var a in existing) a.IsDefault = false;

        db.Addresses.Add(new Address
        {
            CustomerId = CustomerId,
            ReceiverName = m.ReceiverName.Trim(),
            Phone = m.Phone.Trim(),
            Street = m.Street.Trim(),
            Ward = m.Ward.Trim(),
            District = m.District.Trim(),
            Province = m.Province.Trim(),
            IsDefault = m.IsDefault || existing.Count == 0
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm địa chỉ mới.";
        return RedirectToAction(nameof(Addresses));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefaultAddress(int id)
    {
        var target = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.CustomerId == CustomerId);
        if (target == null) return NotFound();
        var addresses = await db.Addresses.Where(a => a.CustomerId == CustomerId).ToListAsync();
        foreach (var a in addresses) a.IsDefault = a.Id == id;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã đặt làm địa chỉ mặc định.";
        return RedirectToAction(nameof(Addresses));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var target = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.CustomerId == CustomerId);
        if (target == null) return NotFound();
        var wasDefault = target.IsDefault;
        db.Addresses.Remove(target);
        await db.SaveChangesAsync();
        if (wasDefault)
        {
            var replacement = await db.Addresses.Where(a => a.CustomerId == CustomerId).OrderBy(a => a.Id).FirstOrDefaultAsync();
            if (replacement != null)
            {
                replacement.IsDefault = true;
                await db.SaveChangesAsync();
            }
        }
        TempData["Success"] = "Đã xóa địa chỉ.";
        return RedirectToAction(nameof(Addresses));
    }

    [Authorize, HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var c = await db.Customers.FindAsync(CustomerId);
        if (c == null) return NotFound();
        if (hasher.VerifyHashedPassword(c, c.PasswordHash, m.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(nameof(m.CurrentPassword), "Mật khẩu hiện tại không đúng.");
            return View(m);
        }

        c.PasswordHash = hasher.HashPassword(c, m.NewPassword);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(nameof(Profile));
    }

    private int CustomerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task SignIn(Customer c, bool persistent)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, c.Id.ToString()),
            new Claim(ClaimTypes.Name, c.FullName),
            new Claim(ClaimTypes.Email, c.Email),
            new Claim(ClaimTypes.Role, "Customer")
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = persistent });
    }
}
