using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
using webdaythethao.ViewModels;
namespace webdaythethao.Controllers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext db;
    public ProductController(ApplicationDbContext db) => this.db = db;

    [HttpGet]
    public async Task<IActionResult> Index(string? search,string? gender,string? brand,string? category,string? sport,string? size,decimal? minPrice,decimal? maxPrice,string? sort,int page=1)
    {
        const int pageSize=12;
        var q=db.Products.Where(p=>p.IsActive)
            .Include(p=>p.Brand).Include(p=>p.Category).Include(p=>p.Images).Include(p=>p.Variants).AsQueryable();

        if(!string.IsNullOrWhiteSpace(search)) q=q.Where(p=>p.Name.Contains(search)||p.Brand.Name.Contains(search)||p.Sport.Contains(search)||p.ShortDescription.Contains(search));
        // Unisex has its own explicit tab so the women's/men's edits do not repeat the same records.
        if(!string.IsNullOrWhiteSpace(gender)&&Enum.TryParse<ProductGender>(gender,true,out var g)) q=q.Where(p=>p.Gender==g);
        if(!string.IsNullOrWhiteSpace(brand)) q=q.Where(p=>p.Brand.Slug==brand);
        if(!string.IsNullOrWhiteSpace(category)) q=q.Where(p=>p.Category.Slug==category);
        if(!string.IsNullOrWhiteSpace(sport)) q=q.Where(p=>p.Sport==sport);
        if(!string.IsNullOrWhiteSpace(size)) q=q.Where(p=>p.Variants.Any(v=>v.Size==size&&v.StockQuantity>0));
        if(minPrice.HasValue) q=q.Where(p=>(p.SalePrice??p.BasePrice)>=minPrice.Value);
        if(maxPrice.HasValue) q=q.Where(p=>(p.SalePrice??p.BasePrice)<=maxPrice.Value);

        q=sort switch
        {
            "price-asc"=>q.OrderBy(p=>p.SalePrice??p.BasePrice).ThenByDescending(p=>p.Id),
            "price-desc"=>q.OrderByDescending(p=>p.SalePrice??p.BasePrice).ThenByDescending(p=>p.Id),
            "best"=>q.OrderByDescending(p=>p.IsBestSeller).ThenByDescending(p=>p.IsFeatured).ThenByDescending(p=>p.Id),
            _=>q.OrderByDescending(p=>p.IsNew).ThenByDescending(p=>p.CreatedAt).ThenByDescending(p=>p.Id)
        };

        var total=await q.CountAsync();
        var totalPages=Math.Max(1,(int)Math.Ceiling(total/(double)pageSize));
        page=Math.Clamp(page,1,totalPages);
        var products=await q.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();

        return View(new ProductListViewModel
        {
            Products=products,
            Brands=await db.Brands.Where(b=>b.IsActive&&b.Products.Any(p=>p.IsActive)).OrderBy(b=>b.Name).ToListAsync(),
            Categories=await db.Categories.Where(c=>c.IsActive).OrderBy(c=>c.DisplayOrder).ToListAsync(),
            Search=search,Gender=gender,Brand=brand,Category=category,Sport=sport,Size=size,MinPrice=minPrice,MaxPrice=maxPrice,Sort=sort,
            CurrentPage=page,PageSize=pageSize,TotalItems=total
        });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string slug,string? returnUrl=null)
    {
        var p=await db.Products.Where(p=>p.IsActive&&p.Slug==slug)
            .Include(p=>p.Brand).Include(p=>p.Category).Include(p=>p.Images).Include(p=>p.Variants)
            .Include(p=>p.Reviews).ThenInclude(r=>r.Customer).FirstOrDefaultAsync();
        if(p==null) return NotFound();

        var colorways = await db.Products.Where(x=>x.IsActive&&x.Name==p.Name&&x.BrandId==p.BrandId&&x.Gender==p.Gender)
            .Include(x=>x.Images).Include(x=>x.Variants).OrderBy(x=>x.Id).ToListAsync();

        var cid=int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:(int?)null;
        var related=await db.Products.Where(x=>x.IsActive&&x.Id!=p.Id&&(x.CategoryId==p.CategoryId||x.BrandId==p.BrandId))
            .Include(x=>x.Brand).Include(x=>x.Category).Include(x=>x.Images).Include(x=>x.Variants)
            .OrderByDescending(x=>x.IsBestSeller).ThenByDescending(x=>x.IsNew).Take(8).ToListAsync();

        var wish=cid.HasValue&&await db.Wishlists.AnyAsync(w=>w.CustomerId==cid&&w.ProductId==p.Id);
        Review? existing=null;
        var canReview=false;
        string? reviewMessage=null;
        if(cid.HasValue)
        {
            existing=await db.Reviews.FirstOrDefaultAsync(r=>r.CustomerId==cid&&r.ProductId==p.Id);
            canReview=await db.Orders.AnyAsync(o=>o.CustomerId==cid&&o.Status==OrderStatus.HoanThanh&&o.Items.Any(i=>i.ProductId==p.Id));
            if(!canReview) reviewMessage="Bạn có thể đánh giá sau khi đơn chứa sản phẩm này đã hoàn thành.";
        }
        else reviewMessage="Đăng nhập để đánh giá sản phẩm sau khi mua hàng.";

        var previous=await db.Products.Where(x=>x.IsActive&&x.CategoryId==p.CategoryId&&x.Id<p.Id).OrderByDescending(x=>x.Id).FirstOrDefaultAsync();
        var next=await db.Products.Where(x=>x.IsActive&&x.CategoryId==p.CategoryId&&x.Id>p.Id).OrderBy(x=>x.Id).FirstOrDefaultAsync();
        if(previous==null) previous=await db.Products.Where(x=>x.IsActive&&x.CategoryId==p.CategoryId&&x.Id!=p.Id).OrderByDescending(x=>x.Id).FirstOrDefaultAsync();
        if(next==null) next=await db.Products.Where(x=>x.IsActive&&x.CategoryId==p.CategoryId&&x.Id!=p.Id).OrderBy(x=>x.Id).FirstOrDefaultAsync();

        return View(new ProductDetailViewModel
        {
            Product=p,Colorways=colorways,RelatedProducts=related,IsWishlisted=wish,CanReview=canReview,ExistingReview=existing,ReviewMessage=reviewMessage,
            ReturnUrl=!string.IsNullOrWhiteSpace(returnUrl)&&Url.IsLocalUrl(returnUrl)?returnUrl:null,PreviousProduct=previous,NextProduct=next
        });
    }
}
