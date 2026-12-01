using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
namespace webdaythethao.Controllers;

[Authorize]
public class ReviewController : Controller
{
    private readonly ApplicationDbContext db;
    public ReviewController(ApplicationDbContext db)=>this.db=db;

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId,int rating,string content,string slug,string? returnUrl=null)
    {
        var cid=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var purchased=await db.Orders.AnyAsync(o=>o.CustomerId==cid&&o.Status==OrderStatus.HoanThanh&&o.Items.Any(i=>i.ProductId==productId));
        if(!purchased||rating<1||rating>5||string.IsNullOrWhiteSpace(content))
        {
            TempData["Error"]="Đánh giá chỉ mở sau khi bạn đã nhận sản phẩm và đơn hàng hoàn thành.";
            return RedirectToAction("Detail","Product",new{slug,returnUrl});
        }

        var review=await db.Reviews.FirstOrDefaultAsync(r=>r.CustomerId==cid&&r.ProductId==productId);
        var isNew=review==null;
        if(review==null)
        {
            review=new Review{ProductId=productId,CustomerId=cid};
            db.Reviews.Add(review);
        }
        review.Rating=rating;
        review.Content=content.Trim();
        review.CreatedAt=DateTime.UtcNow;
        review.IsApproved=true;
        await db.SaveChangesAsync();
        TempData["Success"]=isNew?"Cảm ơn bạn đã đánh giá sản phẩm.":"Đánh giá của bạn đã được cập nhật.";
        return RedirectToAction("Detail","Product",new{slug,returnUrl});
    }
}
