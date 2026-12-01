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
     var featured = await Q().Where(p=>p.IsFeatured).OrderByDescending(p=>p.Id).ToListAsync();
     var representatives = new[] { audience.FirstOrDefault(p=>p.Slug=="studio-im2541-101") ?? audience.First(p=>p.Gender==ProductGender.Nam), audience.FirstOrDefault(p=>p.Slug=="studio-iv5682-001") ?? audience.First(p=>p.Gender==ProductGender.Nu), audience.FirstOrDefault(p=>p.Slug=="studio-if2893-607") ?? audience.First(p=>p.Gender==ProductGender.TreEm) };
     return View(new HomeViewModel {
         ShowcaseProducts=await Q().Where(p=>p.Slug=="studio-eg7597"||p.Slug=="studio-gw0296"||p.Slug=="studio-fv5304").OrderBy(p=>p.Id).ToListAsync(),
         AudienceProducts=representatives.ToList(),
         FeaturedProducts=featured.GroupBy(p=>p.Name).Select(g=>g.First()).Take(8).ToList(),
         NewProducts=featured.Where(p=>p.IsNew).GroupBy(p=>p.Name).Select(g=>g.First()).Take(8).ToList()
     });
 }
 public IActionResult Privacy()=>View();
 [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)] public IActionResult Error()=>View(new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});
}
