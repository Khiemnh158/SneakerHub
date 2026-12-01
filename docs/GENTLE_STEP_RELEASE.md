# Gentle Step / Customer UI

Slogan: **Not just shoes, but every gentle step.**

## Đã triển khai

- Trang chủ có carousel ba giày, chuyển vị trí/độ mờ/kích cỡ, chuyển chữ đồng bộ, kéo ngang, nút dừng và giảm chuyển động. Chuyển sang chi tiết dùng View Transitions ở trình duyệt hỗ trợ, trình duyệt khác vẫn điều hướng bình thường.
- Giữ nguyên tab Nam/Nữ/Trẻ em; thêm danh mục đúng đối tượng và nhãn Unisex.
- Thiết kế chung mới cho danh sách/lọc, card, chi tiết/gallery/size/phối màu, giỏ/voucher, checkout, login/register, hồ sơ/địa chỉ/mật khẩu, wishlist, lịch sử/chi tiết đơn, tra cứu, hỗ trợ và privacy.
- Giữ nguyên hai file video cũ, byte hash không đổi: Adidas lifestyle và Nike campaign. Có lazy load, pause/play, bật/tắt âm; dừng khi ra khỏi vùng xem hoặc tab ẩn.
- Thêm 17 sản phẩm/phối màu mới: 4 nam, 4 nữ, 4 trẻ em, 5 unisex; 45 ảnh sản phẩm (Nike có ba góc mỗi phối màu, Yeezy có một ảnh). Không gán ảnh thương hiệu cho các SKU khác nhau.
- Danh mục demo cũ có ảnh không khớp được ngừng hiển thị một lần khi cài bộ mới; không xóa record, ID biến thể, giỏ hoặc đơn cũ. Giỏ có sản phẩm ngừng bán sẽ bị chặn checkout và yêu cầu bỏ sản phẩm đó.
- Seed mới không tự nạp lại tồn kho hoặc giá đã chỉnh khi khởi động.
- Trang đặt hàng thành công kiểm tra đăng nhập và quyền sở hữu đơn.

## Phạm vi dữ liệu

Giá VND, size và tồn kho khởi tạo (8 mỗi size) là **dữ liệu demo để phát triển**, không phải giá/tồn kho được xác nhận bởi chủ shop hoặc hãng. Cần nhập tồn kho, dải size và giá thật trước phát hành bán hàng. Nguồn đối chiếu chỉ xác nhận tên/mã phối màu/đối tượng/ảnh, không xác nhận lượng hàng của shop.

Ảnh mới từ Nike chính thức, KREAM, Wethenew, YesOriginal. Video tham khảo Pinterest dùng làm hướng chuyển động; hai video trong website là hai file đã có sẵn. Cần xác nhận quyền media trước phát hành thương mại.

## Kiểm tra

- Build .NET: 0 lỗi, 0 cảnh báo biên dịch.
- HTTP: trang chủ, danh sách và lọc đối tượng, phân trang/sắp xếp, chi tiết và link đổi màu, giỏ, auth, hỗ trợ, tra cứu, privacy; các trang thành viên.
- Database riêng SneakerHubGentleUiQa: giỏ khách → đăng ký → checkout → đơn COD QA → giảm đúng tồn kho; chặn xem success khi chưa đăng nhập; chặn returnUrl ngoài website.
- Kiểm tra video hash và tài nguyên trang chủ trả HTTP 200.
- Đã xem desktop và responsive 390×844 bằng Edge; phát hiện và sửa menu/spacing ở mobile. Cần kiểm tra thêm trên thiết bị iOS/Safari thật.

## Chưa triển khai

- Admin, Staff và AI support vẫn thuộc giai đoạn tiếp theo.
- Thanh toán QR/MoMo/thẻ vẫn là mô phỏng từ source gốc, không có giao dịch thật.
- Không có model 3D xoay 360°; hiệu ứng dùng ảnh 2D.
- Cạnh tranh tồn/voucher và chống gửi đơn lặp cần xử lý trước production.

## Nguồn từng mã phối màu

| Mã | Tên | Đối tượng | Nguồn |
|---|---|---|---|
| IH4119-011 | Nike Air Max Dn8 | Nam | [Đối chiếu](https://www.nike.com/t/air-max-dn8-mens-shoes-YPsmAOxu/IH4119-011) |
| IH4119-010 | Nike Air Max Dn8 | Nam | [Đối chiếu](https://www.nike.com/t/air-max-dn8-mens-shoes-YPsmAOxu/IH4119-010) |
| IX4837-253 | Nike Air Force 1 '07 | Nam | [Đối chiếu](https://www.nike.com/t/IX4837-253) |
| IX7257-133 | Nike Air Force 1 '07 | Nam | [Đối chiếu](https://www.nike.com/t/IX7257-133) |
| IH0388-001 | Nike V2K Run | Nu | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/IH0388-001) |
| FD0736-003 | Nike V2K Run | Nu | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-003) |
| FD0736-118 | Nike V2K Run | Nu | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-118) |
| FD0736-119 | Nike V2K Run | Nu | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-119) |
| IO2338-002 | Nike Star Runner Utility | TreEm | [Đối chiếu](https://www.nike.com/t/star-runner-utility-big-kids-running-shoes-LfxvHb1X/IO2338-002) |
| IO2338-616 | Nike Star Runner Utility | TreEm | [Đối chiếu](https://www.nike.com/t/star-runner-utility-big-kids-running-shoes-LfxvHb1X/IO2338-616) |
| IU7765-009 | Nike Dunk Low | TreEm | [Đối chiếu](https://www.nike.com/t/dunk-low-little-kids-shoes-C6spohtb/IU7765-009) |
| IM7171-301 | Nike Dunk Low | TreEm | [Đối chiếu](https://www.nike.com/t/dunk-low-little-kids-shoes-C6spohtb/IM7171-301) |
| CN0149-001 | Nike P-6000 | Unisex | [Đối chiếu](https://www.nike.com/t/p-6000-shoes-nX3hJMZg/CN0149-001) |
| IX7928-486 | Nike P-6000 | Unisex | [Đối chiếu](https://www.nike.com/t/p-6000-shoes-nX3hJMZg/IX7928-486) |
| EG7597 | adidas Yeezy Boost 700 | Unisex | [Đối chiếu](https://kream.co.kr/products/19596) |
| GW0296 | adidas Yeezy Boost 700 | Unisex | [Đối chiếu](https://wethenew.com/products/adidas-yeezy-boost-700-wash-orange) |
| FV5304 | adidas Yeezy Boost 700 | Unisex | [Đối chiếu](https://yesoriginal.com.ua/uk/krossovki-adidas-yeezy-boost-700-black-fv5304) |
