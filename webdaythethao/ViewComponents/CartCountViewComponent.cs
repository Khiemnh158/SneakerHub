using Microsoft.AspNetCore.Mvc;
using webdaythethao.Services;
namespace webdaythethao.ViewComponents;
public class CartCountViewComponent:ViewComponent{readonly ICartService cart;public CartCountViewComponent(ICartService cart)=>this.cart=cart;public async Task<IViewComponentResult> InvokeAsync()=>View(await cart.GetItemCountAsync());}
