using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webdaythethao.Data;
using webdaythethao.Models;
using webdaythethao.ViewModels;
namespace webdaythethao.Controllers;
public class HomeController:Controller
{
 readonly ApplicationDbContext db; readonly ILogger<HomeController> logger;
 public HomeController(ApplicationDbContext db,ILogger<HomeController> logger){this.db=db;this.logger=logger;}
 public async Task<IActionResult> Index()
 {
     IQueryable<Product> Q()=>db.Products.Where(p=>p.IsActive).Include(p=>p.Brand).Include(p=>p.Category).Include(p=>p.Images).Include(p=>p.Variants).AsSplitQuery();
     var audience = await Q().Where(p=>p.Gender!=ProductGender.Unisex).OrderBy(p=>p.Id).ToListAsync();
     return View(new HomeViewModel {
         ShowcaseProducts=await Q().Where(p=>p.Slug=="studio-eg7597"||p.Slug=="studio-gw0296"||p.Slug=="studio-fv5304").OrderBy(p=>p.Id).ToListAsync(),
         AudienceProducts=audience.GroupBy(p=>p.Gender).Select(g=>g.First()).ToList(),
         FeaturedProducts=await Q().Where(p=>p.IsFeatured).OrderBy(p=>p.Id).Take(8).ToListAsync(),
         NewProducts=await Q().Where(p=>p.IsNew).OrderByDescending(p=>p.CreatedAt).Take(8).ToListAsync()
     });
 }
 public IActionResult Privacy()=>View();
 [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)] public IActionResult Error()=>View(new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});
}
