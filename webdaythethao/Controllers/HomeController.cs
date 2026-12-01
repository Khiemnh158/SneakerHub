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
 public async Task<IActionResult> Index(){IQueryable<Product> Q()=>db.Products.Where(p=>p.IsActive).Include(p=>p.Brand).Include(p=>p.Category).Include(p=>p.Images).Include(p=>p.Variants);return View(new HomeViewModel{FeaturedProducts=await Q().Where(p=>p.IsFeatured).Take(8).ToListAsync(),NewProducts=await Q().Where(p=>p.IsNew).OrderByDescending(p=>p.CreatedAt).Take(8).ToListAsync(),BestSellers=await Q().Where(p=>p.IsBestSeller).Take(8).ToListAsync()});}
 public IActionResult Privacy()=>View();
 [ResponseCache(Duration=0,Location=ResponseCacheLocation.None,NoStore=true)] public IActionResult Error()=>View(new ErrorViewModel{RequestId=Activity.Current?.Id??HttpContext.TraceIdentifier});
}
