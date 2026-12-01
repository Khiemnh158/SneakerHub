using Microsoft.AspNetCore.Mvc;
using webdaythethao.Services;
namespace webdaythethao.Controllers;
public class CartController:Controller
{
 readonly ICartService cart; public CartController(ICartService cart)=>this.cart=cart;
 public async Task<IActionResult> Index()=>View(await cart.GetSummaryAsync());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Add(int variantId,int quantity=1,string? returnUrl=null){try{await cart.AddAsync(variantId,quantity);TempData["Success"]="Đã thêm sản phẩm vào giỏ hàng.";}catch(InvalidOperationException ex){TempData["Error"]=ex.Message;}return !string.IsNullOrWhiteSpace(returnUrl)&&Url.IsLocalUrl(returnUrl)?Redirect(returnUrl):RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Update(int itemId,int quantity){await cart.UpdateQuantityAsync(itemId,quantity);return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ChangeVariant(int itemId,int variantId){await cart.ChangeVariantAsync(itemId,variantId);return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Remove(int itemId){await cart.RemoveAsync(itemId);return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ApplyVoucher(string code){var r=await cart.ApplyVoucherAsync(code);TempData[r.Success?"Success":"Error"]=r.Message;return RedirectToAction(nameof(Index));}
}
