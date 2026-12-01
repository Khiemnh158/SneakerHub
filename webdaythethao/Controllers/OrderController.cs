using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
using webdaythethao.ViewModels;
namespace webdaythethao.Controllers;
public class OrderController:Controller
{
 readonly ApplicationDbContext db; public OrderController(ApplicationDbContext db)=>this.db=db;
 [Authorize] public async Task<IActionResult> MyOrders(){var cid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);return View(await db.Orders.Where(o=>o.CustomerId==cid).Include(o=>o.Items).OrderByDescending(o=>o.CreatedAt).ToListAsync());}
 [Authorize] public async Task<IActionResult> Detail(int id){var cid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);var o=await db.Orders.Where(o=>o.Id==id&&o.CustomerId==cid).Include(o=>o.Items).FirstOrDefaultAsync();return o==null?NotFound():View(o);}
 [Authorize,HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id){var cid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);var o=await db.Orders.Include(x=>x.Items).FirstOrDefaultAsync(x=>x.Id==id&&x.CustomerId==cid);if(o==null)return NotFound();if(o.Status!=OrderStatus.ChoXacNhan){TempData["Error"]="Đơn hàng đã được xử lý nên không thể hủy.";return RedirectToAction(nameof(Detail),new{id});}foreach(var item in o.Items){var v=await db.ProductVariants.FindAsync(item.ProductVariantId);if(v!=null)v.StockQuantity+=item.Quantity;}if(!string.IsNullOrWhiteSpace(o.VoucherCode)){var v=await db.Vouchers.FirstOrDefaultAsync(x=>x.Code==o.VoucherCode);if(v!=null&&v.UsedCount>0)v.UsedCount--;}o.Status=OrderStatus.DaHuy;await db.SaveChangesAsync();TempData["Success"]="Đã hủy đơn hàng.";return RedirectToAction(nameof(Detail),new{id});}
 [HttpGet] public IActionResult Track()=>View(new TrackOrderViewModel());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Track(TrackOrderViewModel m){if(!ModelState.IsValid)return View(m);m.Order=await db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.OrderCode==m.OrderCode.Trim()&&o.Phone==m.Phone.Trim());if(m.Order==null)m.Message="Không tìm thấy đơn hàng phù hợp với mã đơn và số điện thoại.";return View(m);}
}
