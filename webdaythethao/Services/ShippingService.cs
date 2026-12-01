namespace webdaythethao.Services;

public record ShippingEstimate(decimal DistanceKm, decimal Fee, bool IsFree, string Message);

public interface IShippingService
{
    ShippingEstimate Estimate(string? province, string? district, decimal orderValueAfterDiscount);
}

public class ShippingService : IShippingService
{
    private const decimal RatePerKm = 5000m;
    private const decimal FreeShippingThreshold = 2000000m;

    private static readonly Dictionary<string, decimal> DistrictDistances = new(StringComparer.OrdinalIgnoreCase)
    {
        ["hoan kiem"] = 4, ["ba dinh"] = 6, ["dong da"] = 7, ["hai ba trung"] = 7,
        ["cau giay"] = 10, ["thanh xuan"] = 11, ["tay ho"] = 11, ["hoang mai"] = 13,
        ["long bien"] = 14, ["nam tu liem"] = 14, ["bac tu liem"] = 16, ["ha dong"] = 18,
        ["thanh tri"] = 18, ["gia lam"] = 20, ["dong anh"] = 23, ["soc son"] = 36,
        ["quan 1"] = 5, ["quan 3"] = 7, ["quan 4"] = 7, ["quan 5"] = 9, ["quan 6"] = 11,
        ["quan 7"] = 12, ["quan 8"] = 12, ["quan 10"] = 9, ["quan 11"] = 10, ["quan 12"] = 17,
        ["binh thanh"] = 9, ["phu nhuan"] = 8, ["tan binh"] = 11, ["tan phu"] = 14,
        ["go vap"] = 14, ["binh tan"] = 18, ["thu duc"] = 19,
        ["hai chau"] = 5, ["thanh khe"] = 7, ["son tra"] = 9, ["ngu hanh son"] = 11,
        ["lien chieu"] = 13, ["cam le"] = 10,
        ["hong bang"] = 6, ["le chan"] = 8, ["ngo quyen"] = 7, ["hai an"] = 11,
        ["kien an"] = 13, ["duong kinh"] = 15,
        ["ninh kieu"] = 6, ["cai rang"] = 10, ["binh thuy"] = 9, ["o mon"] = 18
    };

    private static readonly Dictionary<string, decimal> ProvinceDefaults = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ha noi"] = 15, ["ho chi minh"] = 15, ["tp ho chi minh"] = 15, ["hcm"] = 15,
        ["da nang"] = 12, ["hai phong"] = 12, ["can tho"] = 12,
        ["bac ninh"] = 24, ["hung yen"] = 26, ["ha nam"] = 30, ["hai duong"] = 32,
        ["quang ninh"] = 35, ["thai nguyen"] = 35, ["vinh phuc"] = 34, ["ninh binh"] = 38,
        ["nam dinh"] = 38, ["thai binh"] = 38, ["bac giang"] = 34, ["phu tho"] = 40,
        ["thanh hoa"] = 42, ["nghe an"] = 45, ["hue"] = 32, ["khanh hoa"] = 35,
        ["dong nai"] = 28, ["binh duong"] = 25, ["long an"] = 30, ["ba ria vung tau"] = 35,
        ["tien giang"] = 34, ["ben tre"] = 38, ["vinh long"] = 35, ["an giang"] = 40
    };

    public ShippingEstimate Estimate(string? province, string? district, decimal orderValueAfterDiscount)
    {
        if (orderValueAfterDiscount >= FreeShippingThreshold)
            return new ShippingEstimate(0, 0, true, "Đơn từ 2.000.000đ sau giảm giá được miễn phí vận chuyển.");

        var normalizedDistrict = NormalizeDistrict(district);
        var normalizedProvince = Normalize(province);
        decimal distance;

        if (!string.IsNullOrWhiteSpace(normalizedDistrict) && DistrictDistances.TryGetValue(normalizedDistrict, out var exactDistance))
            distance = exactDistance;
        else if (!string.IsNullOrWhiteSpace(normalizedProvince) && ProvinceDefaults.TryGetValue(normalizedProvince, out var provinceDistance))
            distance = provinceDistance;
        else
            distance = 35;

        var fee = Math.Round(distance * RatePerKm, 0, MidpointRounding.AwayFromZero);
        return new ShippingEstimate(distance, fee, false, $"Khoảng cách giao hàng quy ước {distance:0.#} km · 5.000đ/km.");
    }


    private static string NormalizeDistrict(string? value)
    {
        var text = Normalize(value);
        if (text.StartsWith("huyen ")) text = text[6..].Trim();
        if (text.StartsWith("thi xa ")) text = text[6..].Trim();
        if (text.StartsWith("quan "))
        {
            var rest = text[5..].Trim();
            if (!int.TryParse(rest, out _)) text = rest;
        }
        return text;
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var text = value.Trim().ToLowerInvariant();
        var chars = text.Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
            .ToArray();
        text = new string(chars).Normalize(System.Text.NormalizationForm.FormC)
            .Replace("đ", "d").Replace("tp.", "").Replace("tp ", "").Replace("thanh pho", "").Replace("quan ", "quan ").Trim();
        while (text.Contains("  ")) text = text.Replace("  ", " ");
        return text;
    }
}
