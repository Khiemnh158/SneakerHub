using System.ComponentModel.DataAnnotations;
using webdaythethao.Models;
namespace webdaythethao.ViewModels;
public class HomeViewModel { public List<Product> ShowcaseProducts{get;set;}=new(); public List<Product> AudienceProducts{get;set;}=new(); public List<Product> FeaturedProducts{get;set;}=new(); public List<Product> NewProducts{get;set;}=new(); public List<Product> BestSellers{get;set;}=new(); }
public class ProductListViewModel { public List<Product> Products{get;set;}=new(); public List<Brand> Brands{get;set;}=new(); public List<Category> Categories{get;set;}=new(); public string? Search{get;set;} public string? Gender{get;set;} public string? Brand{get;set;} public string? Category{get;set;} public string? Sport{get;set;} public string? Size{get;set;} public string? Sort{get;set;} public decimal? MinPrice{get;set;} public decimal? MaxPrice{get;set;} public int CurrentPage{get;set;}=1; public int PageSize{get;set;}=10; public int TotalItems{get;set;} public int TotalPages=>Math.Max(1,(int)Math.Ceiling(TotalItems/(double)PageSize)); }
public class ProductDetailViewModel { public List<Product> Colorways{get;set;}=new(); public Product Product{get;set;}=null!; public List<Product> RelatedProducts{get;set;}=new(); public bool IsWishlisted{get;set;} public bool CanReview{get;set;} public Review? ExistingReview{get;set;} public string? ReviewMessage{get;set;} public string? ReturnUrl{get;set;} public Product? PreviousProduct{get;set;} public Product? NextProduct{get;set;} }
public class CartSummaryViewModel { public Cart Cart{get;set;}=null!; public decimal Subtotal{get;set;} public decimal Discount{get;set;} public decimal ShippingFee{get;set;} public decimal Total{get;set;} public decimal FreeShippingThreshold{get;set;}=2000000m; public decimal FreeShippingRemaining=>Math.Max(0,FreeShippingThreshold-(Subtotal-Discount)); public decimal ShippingDistanceKm{get;set;} public bool ShippingCalculated{get;set;} public string? ShippingMessage{get;set;} public string? VoucherMessage{get;set;} }
public class LoginViewModel { [Required,EmailAddress] public string Email{get;set;}=""; [Required,DataType(DataType.Password)] public string Password{get;set;}=""; public bool RememberMe{get;set;} public string? ReturnUrl{get;set;} }
public class RegisterViewModel { public string? ReturnUrl { get; set; } [Required,Display(Name="Họ và tên")] public string FullName{get;set;}=""; [Required,EmailAddress] public string Email{get;set;}=""; [Required,Display(Name="Số điện thoại")] public string Phone{get;set;}=""; [Required,MinLength(6),DataType(DataType.Password)] public string Password{get;set;}=""; [Required,DataType(DataType.Password),Compare(nameof(Password))] public string ConfirmPassword{get;set;}=""; }
public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận.")]
    public string ReceiverName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại chưa đúng định dạng.")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số nhà, tên đường.")]
    public string Street { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập phường/xã.")]
    public string Ward { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập quận/huyện.")]
    public string District { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
    public string Province { get; set; } = "";

    public string? Note { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.COD;

    public bool SaveAddress { get; set; }
    public CartSummaryViewModel? Summary { get; set; }
    public List<Address> SavedAddresses { get; set; } = new();
}
public class TrackOrderViewModel { [Required] public string OrderCode{get;set;}=""; [Required] public string Phone{get;set;}=""; public Order? Order{get;set;} public string? Message{get;set;} }
public class UpdateProfileViewModel { [Required,Display(Name="Họ và tên")] public string FullName{get;set;}=""; [Required,Display(Name="Số điện thoại")] public string Phone{get;set;}=""; }
public class ChangePasswordViewModel { [Required,DataType(DataType.Password),Display(Name="Mật khẩu hiện tại")] public string CurrentPassword{get;set;}=""; [Required,MinLength(6),DataType(DataType.Password),Display(Name="Mật khẩu mới")] public string NewPassword{get;set;}=""; [Required,DataType(DataType.Password),Compare(nameof(NewPassword)),Display(Name="Nhập lại mật khẩu mới")] public string ConfirmPassword{get;set;}=""; }
public class AddressViewModel { [Required,Display(Name="Người nhận")] public string ReceiverName{get;set;}=""; [Required,Phone,Display(Name="Số điện thoại")] public string Phone{get;set;}=""; [Required,Display(Name="Số nhà, đường")] public string Street{get;set;}=""; [Required,Display(Name="Phường/Xã")] public string Ward{get;set;}=""; [Required,Display(Name="Quận/Huyện")] public string District{get;set;}=""; [Required,Display(Name="Tỉnh/Thành phố")] public string Province{get;set;}=""; public bool IsDefault{get;set;} }
