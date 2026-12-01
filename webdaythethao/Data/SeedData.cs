using Microsoft.EntityFrameworkCore;
using webdaythethao.Models;
namespace webdaythethao.Data;

public static class SeedData
{
    private record Shoe(string Name,string Slug,string Brand,string Cat,ProductGender Gender,string Sport,decimal Price,decimal? Sale,bool Featured,bool IsNew,bool Best,string C1,string H1,string C2,string H2);

    public static async Task InitializeAsync(ApplicationDbContext db)
    {
        var brandDefs=new[]{
            ("Nike","nike"),("Adidas","adidas"),("Puma","puma"),("New Balance","new-balance"),("ASICS","asics"),("Converse","converse"),("Vans","vans")
        };
        var categoryDefs=new[]{
            ("Chạy bộ","running",1),("Bóng đá","football",2),("Bóng rổ","basketball",3),("Training","training",4),("Lifestyle","lifestyle",5),("Outdoor","outdoor",6)
        };

        foreach(var x in brandDefs)
            if(!await db.Brands.AnyAsync(b=>b.Slug==x.Item2)) db.Brands.Add(new Brand{Name=x.Item1,Slug=x.Item2});
        foreach(var x in categoryDefs)
            if(!await db.Categories.AnyAsync(c=>c.Slug==x.Item2)) db.Categories.Add(new Category{Name=x.Item1,Slug=x.Item2,DisplayOrder=x.Item3});
        await db.SaveChangesAsync();

        var brands=await db.Brands.ToDictionaryAsync(x=>x.Name);
        var cats=await db.Categories.ToDictionaryAsync(x=>x.Name);
        var data=new[]{
            new Shoe("Pegasus Velocity 41","nike-pegasus-velocity-41","Nike","Chạy bộ",ProductGender.Nam,"Running",3590000,null,true,true,true,"White Volt","#eaf14a","Black","#171717"),
            new Shoe("Air Zoom Tempo X","nike-air-zoom-tempo-x","Nike","Chạy bộ",ProductGender.Nu,"Running",4290000,3890000,true,false,true,"Coral","#ff6f61","White","#f3f3f3"),
            new Shoe("Mercurial Strike Pro","nike-mercurial-strike-pro","Nike","Bóng đá",ProductGender.Nam,"Football",3190000,null,false,true,true,"Crimson","#dd183b","Black","#111111"),
            new Shoe("Court Vision Street","nike-court-vision-street","Nike","Lifestyle",ProductGender.Unisex,"Lifestyle",2390000,1990000,true,false,false,"White","#eeeeee","Navy","#17233a"),
            new Shoe("Ultraboost Nova","adidas-ultraboost-nova","Adidas","Chạy bộ",ProductGender.Unisex,"Running",5200000,null,true,true,true,"Lime","#cbff4a","Cloud White","#f1f1ef"),
            new Shoe("Adizero Rapid SL","adidas-adizero-rapid-sl","Adidas","Chạy bộ",ProductGender.Nam,"Running",4200000,3790000,true,false,true,"Solar Orange","#ff7b22","Black","#111111"),
            new Shoe("Predator Control Elite","adidas-predator-control-elite","Adidas","Bóng đá",ProductGender.Nam,"Football",4890000,null,false,true,true,"Red Black","#e72b36","White Red","#f1f1f1"),
            new Shoe("Samba Motion","adidas-samba-motion","Adidas","Lifestyle",ProductGender.Nu,"Lifestyle",2800000,null,true,false,true,"Cream","#ddd0b4","Black","#161616"),
            new Shoe("Deviate Nitro Pulse","puma-deviate-nitro-pulse","Puma","Chạy bộ",ProductGender.Nam,"Running",3990000,3490000,true,true,true,"Electric Blue","#0b75c9","Black Lime","#262626"),
            new Shoe("Future Playmaker","puma-future-playmaker","Puma","Bóng đá",ProductGender.Nam,"Football",3290000,null,false,true,false,"Neon Green","#8bea3c","Purple","#5a2aa4"),
            new Shoe("All-Pro Court","puma-all-pro-court","Puma","Bóng rổ",ProductGender.Unisex,"Basketball",3690000,null,true,false,true,"Red","#c92532","White","#eeeeee"),
            new Shoe("Suede Classic Move","puma-suede-classic-move","Puma","Lifestyle",ProductGender.Nu,"Lifestyle",2190000,1890000,false,false,true,"Rose","#c97983","Black","#1c1c1c"),
            new Shoe("Fresh Foam 1080 Flow","new-balance-fresh-foam-1080-flow","New Balance","Chạy bộ",ProductGender.Nam,"Running",4390000,null,true,true,true,"Grey","#8f9598","Blue","#2e648d"),
            new Shoe("FuelCell Rebel Sprint","new-balance-fuelcell-rebel-sprint","New Balance","Chạy bộ",ProductGender.Nu,"Running",3890000,null,false,true,true,"Mint","#89c6b7","Pink","#e789a1"),
            new Shoe("550 Heritage Court","new-balance-550-heritage-court","New Balance","Lifestyle",ProductGender.Unisex,"Lifestyle",3190000,2890000,true,false,true,"White Green","#e8eadf","White Navy","#e5e5e5"),
            new Shoe("Kids 574 Sprint","new-balance-kids-574-sprint","New Balance","Lifestyle",ProductGender.TreEm,"Lifestyle",1690000,null,false,true,false,"Sky","#62a8ce","Sand","#cbb793"),
            new Shoe("Gel-Kayano Motion","asics-gel-kayano-motion","ASICS","Chạy bộ",ProductGender.Nam,"Running",4590000,null,true,false,true,"Black Cyan","#1e1f21","White Blue","#eeeeee"),
            new Shoe("Novablast Energy","asics-novablast-energy","ASICS","Chạy bộ",ProductGender.Nu,"Running",3790000,null,false,true,true,"Lavender","#a79adb","White","#f4f4f2"),
            new Shoe("Court FF Control","asics-court-ff-control","ASICS","Training",ProductGender.Unisex,"Tennis",3490000,3190000,false,false,false,"White Lime","#f1f1ed","Blue","#1e5d98"),
            new Shoe("Trail Scout Peak","asics-trail-scout-peak","ASICS","Outdoor",ProductGender.Nam,"Outdoor",2990000,null,true,true,false,"Earth","#745947","Black","#1b1b1b"),
            new Shoe("Chuck 70 Motion","converse-chuck-70-motion","Converse","Lifestyle",ProductGender.Unisex,"Lifestyle",2190000,null,true,false,true,"Black","#141414","Parchment","#e5ddcb"),
            new Shoe("Run Star Trainer","converse-run-star-trainer","Converse","Training",ProductGender.Nu,"Training",2490000,2190000,false,true,false,"Silver","#a9adb0","Burgundy","#6c2835"),
            new Shoe("Kids All Star Easy","converse-kids-all-star-easy","Converse","Lifestyle",ProductGender.TreEm,"Lifestyle",1390000,null,false,true,true,"Red","#d43d44","Blue","#3d67a2"),
            new Shoe("Mini Runner Play","nike-mini-runner-play","Nike","Chạy bộ",ProductGender.TreEm,"Running",1590000,1390000,false,true,true,"Volt","#d9ed4b","Pink","#f08ea2"),
            new Shoe("Vomero Glide 18","nike-vomero-glide-18","Nike","Chạy bộ",ProductGender.Nam,"Running",4190000,null,true,true,false,"White Grey","#d9d9d9","Midnight Navy","#172037"),
            new Shoe("Structure React 26","nike-structure-react-26","Nike","Chạy bộ",ProductGender.Nu,"Running",3890000,3490000,false,true,true,"Pink Foam","#ef9cad","Black White","#1f1f1f"),
            new Shoe("Phantom GX Academy","nike-phantom-gx-academy","Nike","Bóng đá",ProductGender.Nam,"Football",2890000,null,false,true,false,"Blue Ice","#56a7d9","Black Volt","#1a1a1a"),
            new Shoe("Air Max Pulse Street","nike-air-max-pulse-street","Nike","Lifestyle",ProductGender.Unisex,"Lifestyle",3990000,null,true,false,true,"White Olive","#d8dacd","Black Red","#202020"),
            new Shoe("Supernova Rise 3","adidas-supernova-rise-3","Adidas","Chạy bộ",ProductGender.Nu,"Running",3490000,null,true,true,true,"Cloud White","#eeeeea","Core Black","#191919"),
            new Shoe("Adistar Cushion Pro","adidas-adistar-cushion-pro","Adidas","Chạy bộ",ProductGender.Nam,"Running",4490000,3990000,false,true,false,"Navy Orange","#1b2c50","Grey Mint","#899396"),
            new Shoe("Campus Urban 00","adidas-campus-urban-00","Adidas","Lifestyle",ProductGender.Unisex,"Lifestyle",2690000,null,true,false,true,"Grey White","#999999","Green White","#4f6b55"),
            new Shoe("Rapidmove Trainer 2","adidas-rapidmove-trainer-2","Adidas","Training",ProductGender.Nu,"Training",2790000,null,false,true,false,"White Pink","#f0eded","Black White","#171717"),
            new Shoe("Velocity Nitro 4","puma-velocity-nitro-4","Puma","Chạy bộ",ProductGender.Nam,"Running",3290000,null,true,true,true,"Navy Orange","#192443","White Mint","#f2f3ef"),
            new Shoe("Magnify Nitro Soft","puma-magnify-nitro-soft","Puma","Chạy bộ",ProductGender.Nu,"Running",3590000,3190000,false,true,false,"Lavender","#aaa1cf","Black Rose","#252525"),
            new Shoe("Playmaker Pro Court","puma-playmaker-pro-court","Puma","Bóng rổ",ProductGender.Unisex,"Basketball",3390000,null,true,false,false,"White Red","#efefef","Black Orange","#1b1b1b"),
            new Shoe("Caven Street Classic","puma-caven-street-classic","Puma","Lifestyle",ProductGender.Nam,"Lifestyle",1990000,null,false,true,true,"White Olive","#efefea","Navy White","#1a2741"),
            new Shoe("Fresh Foam X More","new-balance-fresh-foam-x-more","New Balance","Chạy bộ",ProductGender.Nam,"Running",4290000,null,true,true,true,"Grey Blue","#8c99a0","Black White","#202020"),
            new Shoe("FuelCell Propel V6","new-balance-fuelcell-propel-v6","New Balance","Chạy bộ",ProductGender.Nu,"Running",3290000,2990000,false,true,false,"White Pink","#f1eeee","Navy Mint","#25324c"),
            new Shoe("327 Retro Motion","new-balance-327-retro-motion","New Balance","Lifestyle",ProductGender.Unisex,"Lifestyle",2790000,null,true,false,true,"White Olive","#deded4","Black Grey","#202020"),
            new Shoe("Gel-Nimbus Flow 28","asics-gel-nimbus-flow-28","ASICS","Chạy bộ",ProductGender.Nu,"Running",4690000,null,true,true,true,"White Lavender","#efefef","Navy Blue","#1b2849"),
            new Shoe("Magic Speed Tempo","asics-magic-speed-tempo","ASICS","Chạy bộ",ProductGender.Nam,"Running",4090000,3690000,false,true,true,"Orange Black","#f36d2b","White Navy","#eeeeec"),
            new Shoe("Japan S Court Move","asics-japan-s-court-move","ASICS","Lifestyle",ProductGender.Unisex,"Lifestyle",2290000,null,false,true,false,"White Green","#eeeeea","Black White","#151515"),
            new Shoe("Chuck Taylor Lift Move","converse-chuck-taylor-lift-move","Converse","Lifestyle",ProductGender.Nu,"Lifestyle",2390000,null,true,true,true,"White Pink","#f0eeee","Black White","#171717"),
            new Shoe("Phantom Luna Flow Women","nike-phantom-luna-flow-women","Nike","Bóng đá",ProductGender.Nu,"Football",3490000,null,true,true,true,"White Pink","#efefef","Black Volt","#171717"),
            new Shoe("F50 League Women","adidas-f50-league-women","Adidas","Bóng đá",ProductGender.Nu,"Football",3190000,2890000,true,true,true,"White Blue","#eeeeee","Solar Orange","#ff7824"),
            new Shoe("Future Ultimate Women","puma-future-ultimate-women","Puma","Bóng đá",ProductGender.Nu,"Football",3390000,null,true,true,false,"Lavender","#a79aca","Black Rose","#222222"),
            new Shoe("Furon V8 Women","new-balance-furon-v8-women","New Balance","Bóng đá",ProductGender.Nu,"Football",3290000,null,false,true,true,"White Mint","#efefeb","Crimson","#c9293c"),
            new Shoe("Jr Mercurial Play","nike-jr-mercurial-play","Nike","Bóng đá",ProductGender.TreEm,"Football",1790000,1590000,true,true,true,"Blue Ice","#63a9d3","Black Volt","#181818"),
            new Shoe("Predator League Kids","adidas-predator-league-kids","Adidas","Bóng đá",ProductGender.TreEm,"Football",1690000,null,true,true,true,"Red Black","#cf3340","White Red","#eeeeee"),
            new Shoe("Future Play Kids","puma-future-play-kids","Puma","Bóng đá",ProductGender.TreEm,"Football",1590000,null,false,true,false,"Neon Green","#94db43","Purple","#64429a"),
            new Shoe("442 Junior Control","new-balance-442-junior-control","New Balance","Bóng đá",ProductGender.TreEm,"Football",1490000,null,false,true,false,"Black White","#202020","White Navy","#ededed"),
            new Shoe("Kids Gel Sprint","asics-kids-gel-sprint","ASICS","Chạy bộ",ProductGender.TreEm,"Running",1390000,null,false,true,true,"Sky","#6aaad0","White Mint","#eeeeea"),
            new Shoe("Rapidmove Kids Trainer","adidas-rapidmove-kids-trainer","Adidas","Training",ProductGender.TreEm,"Training",1490000,null,false,true,false,"White Pink","#eeeeee","Navy","#22304a"),
            new Shoe("Court Rider Kids","puma-court-rider-kids","Puma","Bóng rổ",ProductGender.TreEm,"Basketball",1590000,null,false,true,true,"Black Orange","#202020","White Red","#eeeeee"),
            new Shoe("Chuck Street Kids","converse-chuck-street-kids","Converse","Lifestyle",ProductGender.TreEm,"Lifestyle",1290000,null,false,true,false,"Cream","#e7dfcf","Black White","#171717"),
            new Shoe("Court Ace Kids","asics-court-ace-kids","ASICS","Training",ProductGender.TreEm,"Tennis",1490000,null,false,true,false,"White Blue","#eeeeee","Navy Mint","#24314c"),
            new Shoe("Old Skool Sport","vans-old-skool-sport","Vans","Lifestyle",ProductGender.Unisex,"Lifestyle",1990000,null,true,true,true,"Black White","#161616","Navy White","#18263f")
        };

        var adult=new[]{"39","40","40.5","41","42","42.5","43","44"};
        var kid=new[]{"28","29","30","31","32","33","34","35"};
        var rnd=new Random(20260731);

        foreach(var s in data)
        {
            var p=await db.Products.Include(x=>x.Variants).Include(x=>x.Images).FirstOrDefaultAsync(x=>x.Slug==s.Slug);
            if(p==null)
            {
                p=new Product{Slug=s.Slug};
                db.Products.Add(p);
            }
            p.Name=s.Name;
            p.BrandId=brands[s.Brand].Id;
            p.CategoryId=cats[s.Cat].Id;
            p.Gender=s.Gender;
            p.Sport=s.Sport;
            p.ShortDescription=$"{s.Brand} {s.Name} – cân bằng hiệu năng, độ êm và phong cách thể thao hiện đại.";
            p.Description="Thiết kế hướng đến cảm giác vừa vặn, ổn định và dễ sử dụng trong vận động hằng ngày. Tùy dòng sản phẩm, độ ôm chân và cảm giác đệm có thể khác nhau; nên đối chiếu bảng kích cỡ và thử thực tế khi có điều kiện.";
            p.BasePrice=s.Price;
            p.SalePrice=s.Sale;
            p.IsFeatured=s.Featured;
            p.IsNew=s.IsNew;
            p.IsBestSeller=s.Best;
            p.IsActive=true;
            if(p.CreatedAt==default) p.CreatedAt=DateTime.UtcNow.AddDays(-rnd.Next(1,120));
            await db.SaveChangesAsync();

            if(p.Variants.Count==0)
            {
                foreach(var c in new[]{(s.C1,s.H1,"A"),(s.C2,s.H2,"B")})
                    foreach(var size in s.Gender==ProductGender.TreEm?kid:adult)
                        p.Variants.Add(new ProductVariant{ColorName=c.Item1,ColorHex=c.Item2,Size=size,Sku=$"{s.Slug.ToUpperInvariant().Replace('-','_')}-{c.Item3}-{size.Replace(".","")}",StockQuantity=rnd.Next(0,16)});
                await db.SaveChangesAsync();
            }

            foreach(var group in p.Variants.GroupBy(v=>v.ColorName))
                if(group.All(v=>v.StockQuantity<=0)) group.First().StockQuantity=6;

            if(p.Images.Count==0||p.Images.Any(i=>!i.ImageUrl.StartsWith("/images/products/real/",StringComparison.OrdinalIgnoreCase)))
            {
                db.ProductImages.RemoveRange(p.Images);
                p.Images.Clear();
                var colorGroups=p.Variants.GroupBy(v=>v.ColorName).Select(g=>g.First()).ToList();
                for(var colorIndex=0;colorIndex<colorGroups.Count;colorIndex++)
                {
                    var color=colorGroups[colorIndex];
                    var media=MediaForColor(s.Brand,color.ColorName,colorIndex);
                    for(var i=0;i<media.Length;i++)
                        p.Images.Add(new ProductImage{ImageUrl=media[i],ColorName=color.ColorName,AltText=$"{p.Name} - {color.ColorName}",DisplayOrder=i+1,IsPrimary=colorIndex==0&&i==0});
                }
            }
            await db.SaveChangesAsync();
        }

        if(!await db.Vouchers.AnyAsync(x=>x.Code=="WELCOME10"))
            db.Vouchers.Add(new Voucher{Code="WELCOME10",Description="Giảm 10% cho đơn từ 1.000.000đ",DiscountType=DiscountType.Percentage,DiscountValue=10,MinOrderValue=1000000,MaxDiscountAmount=500000,StartAt=DateTime.UtcNow.AddMonths(-1),EndAt=DateTime.UtcNow.AddYears(1),MaxUses=1000});
        if(!await db.Vouchers.AnyAsync(x=>x.Code=="MEMBER200"))
            db.Vouchers.Add(new Voucher{Code="MEMBER200",Description="Thành viên giảm 200.000đ cho đơn từ 2.000.000đ",DiscountType=DiscountType.FixedAmount,DiscountValue=200000,MinOrderValue=2000000,StartAt=DateTime.UtcNow.AddMonths(-1),EndAt=DateTime.UtcNow.AddYears(1),MaxUses=1000,MemberOnly=true});
        await db.SaveChangesAsync();
    }

    private static string[] MediaForColor(string brand,string color,int offset)
    {
        var c=color.ToLowerInvariant();
        var primary=brand switch
        {
            "Nike"=>offset%2==0?"nike-brand.webp":"nike-brand-2.webp",
            "Adidas"=>offset%2==0?"adidas-brand.webp":"adidas-brand-2.webp",
            "Puma"=>offset%2==0?"puma-brand.webp":"puma-brand-2.webp",
            "New Balance"=>offset%2==0?"newbalance-brand.webp":"newbalance-brand-2.webp",
            "ASICS"=>offset%2==0?"asics-brand.webp":"asics-brand-2.webp",
            "Converse"=>offset%2==0?"converse-brand.webp":"converse-brand-2.webp",
            "Vans"=>offset%2==0?"vans-brand.webp":"vans-brand-2.webp",
            _=>"multi-running.webp"
        };
        string[] details;
        if(c.Contains("pink")||c.Contains("rose")||c.Contains("coral")||c.Contains("lavender")) details=new[]{"white-pink.webp","white-mint.webp","grey-knit.webp"};
        else if(c.Contains("orange")||c.Contains("red")||c.Contains("crimson")||c.Contains("burgundy")) details=new[]{"orange-runner.webp","black-orange.webp","multi-running.webp"};
        else if(c.Contains("navy")||c.Contains("blue")||c.Contains("cyan")||c.Contains("sky")) details=new[]{"navy-side.webp","white-navy.webp","navy-top.webp"};
        else if(c.Contains("black")) details=new[]{"black-white-float.webp","black-orange.webp","grey-knit.webp"};
        else if(c.Contains("white")||c.Contains("cream")||c.Contains("silver")||c.Contains("grey")||c.Contains("gray")) details=new[]{"grey-knit.webp","white-olive.webp","white-mint.webp"};
        else details=new[]{"white-olive.webp","multi-running.webp","orange-runner.webp"};
        if(offset%2==1) details=details.Reverse().ToArray();
        return new[]{primary}.Concat(details).Select(x=>$"/images/products/real/{x}").ToArray();
    }
}
