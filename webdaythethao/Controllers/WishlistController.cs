using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
namespace webdaythethao.Controllers;

[Authorize]
public class WishlistController:Controller
{
    readonly ApplicationDbContext db;
    public WishlistController(ApplicationDbContext db)=>this.db=db;
    int Cid=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()=>View(await db.Wishlists.Where(w=>w.CustomerId==Cid).Include(w=>w.Product).ThenInclude(p=>p.Brand).Include(w=>w.Product).ThenInclude(p=>p.Category).Include(w=>w.Product).ThenInclude(p=>p.Images).Include(w=>w.Product).ThenInclude(p=>p.Variants).OrderByDescending(w=>w.CreatedAt).ToListAsync());

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int productId,string? returnUrl=null)
    {
        var item=await db.Wishlists.FirstOrDefaultAsync(w=>w.CustomerId==Cid&&w.ProductId==productId);
        var saved=item==null;
        if(saved) db.Wishlists.Add(new Wishlist{CustomerId=Cid,ProductId=productId});
        else db.Wishlists.Remove(item!);
        await db.SaveChangesAsync();
        if(Request.Headers["X-Requested-With"]=="XMLHttpRequest") return Json(new{saved});
        return !string.IsNullOrWhiteSpace(returnUrl)&&Url.IsLocalUrl(returnUrl)?Redirect(returnUrl):RedirectToAction(nameof(Index));
    }
}
