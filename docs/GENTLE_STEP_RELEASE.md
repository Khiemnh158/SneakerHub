# Gentle Step / Customer UI

Slogan: **Not just shoes, but every gentle step.**

Source bàn giao ngày 01/12/2026 nằm trên **`main`** của repository public. Toàn bộ lịch sử từ `feature/customer-gentle-step` đã được đưa vào `main`; trạng thái công việc hiện tại xem [TODO](../TODO.md). Các kết quả kiểm thử dưới đây đã thực hiện trong các phiên phát triển; lần bàn giao lên main cập nhật tài liệu, không tuyên bố kiểm thử lại toàn bộ nghiệp vụ.

## Đã triển khai

- Trang chủ có carousel ba giày, chuyển vị trí/độ mờ/kích cỡ, chuyển chữ đồng bộ, kéo ngang, nút dừng và giảm chuyển động. Chuyển sang chi tiết dùng View Transitions ở trình duyệt hỗ trợ, trình duyệt khác vẫn điều hướng bình thường.
- Giữ nguyên tab Nam/Nữ/Trẻ em; thêm danh mục đúng đối tượng và nhãn Unisex.
- Thiết kế chung mới cho danh sách/lọc, card, chi tiết/gallery/size/phối màu, giỏ/voucher, checkout, login/register, hồ sơ/địa chỉ/mật khẩu, wishlist, lịch sử/chi tiết đơn, tra cứu, hỗ trợ và privacy.
- Giữ nguyên hai file video cũ, byte hash không đổi: Adidas lifestyle và Nike campaign. Có lazy load, pause/play, bật/tắt âm; dừng khi ra khỏi vùng xem hoặc tab ẩn.
- Danh mục hiện có 26 sản phẩm/phối màu thuộc 16 mẫu: 5 nam, 8 nữ, 6 trẻ em, 7 unisex; 72 ảnh sản phẩm (Nike có ba góc mỗi phối màu, Yeezy có một ảnh). Không gán ảnh thương hiệu cho các SKU khác nhau.
- Danh mục demo cũ có ảnh không khớp được ngừng hiển thị một lần khi cài bộ mới; không xóa record, ID biến thể, giỏ hoặc đơn cũ. Giỏ có sản phẩm ngừng bán sẽ bị chặn checkout và yêu cầu bỏ sản phẩm đó.
- Header căn chung một hàng cho tất cả nhãn menu; ô tìm kiếm rộng 250–340px trên desktop, chuyển thành hàng riêng ở màn hình nhỏ.
- Nút sáng/tối trên header lưu lựa chọn trong trình duyệt; mặc định theo hệ thống. Chế độ tối dùng nền giao diện tối nhưng giữ nguyên độ sáng ảnh giày bằng nền studio sáng và tắt `mix-blend-mode: multiply` cho ảnh.
- Bộ lọc hai hàng độc lập: đối tượng Nam/Nữ/Trẻ em/Unisex và 6 loại giày (đi hằng ngày, chạy bộ, tập luyện, bóng đá, bóng rổ, địa hình). Mỗi thẻ ghi đối tượng. Unisex có tab riêng, không tự lặp trong Nam/Nữ.
- Thêm các mẫu khác hình dáng và công năng: Pegasus Plus 2 nam; Air Rift Florette, Free Metcon 7, Hybrid RN và ACG Pegasus Trail nữ; Flex Runner 4 và Giannis Immortality 4 trẻ em; Mercurial và LeBron cho Unisex. Trường Fit lưu mô tả đối tượng từ hãng cho các mã bổ sung. Trang chủ dùng mẫu đại diện khác nhau, nhóm theo tên để tránh lặp phối màu.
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
- Kiểm tra đọc HTTP trên database chính: tập kết quả từng đối tượng, từng loại giày và các trang phân trang khớp chính xác JSON; tìm theo mã, kết hợp bộ lọc và link giữ size/giá/từ khóa hoạt động. Kiểm tra 26 trang chi tiết, 72 ảnh giải mã được; không trùng hash ảnh chính giữa ba nhóm Nam/Nữ/Trẻ em.
- Kiểm tra trực quan Edge sau bản sửa: header desktop, header màn hình nhỏ, nút theme và lưu sau tải lại; ảnh ba nhóm, card và gallery chi tiết trong chế độ tối. Sửa thêm màu chữ tên sản phẩm và link chi tiết để tránh chữ đen trên nền tối.
- Đã xem desktop và responsive 390×844 bằng Edge; phát hiện và sửa menu/spacing ở mobile. Cần kiểm tra thêm trên thiết bị iOS/Safari thật.

## Chưa triển khai

- Admin, Staff và AI support vẫn thuộc giai đoạn tiếp theo.
- Thanh toán QR/MoMo/thẻ vẫn là mô phỏng từ source gốc, không có giao dịch thật.
- Không có model 3D xoay 360°; hiệu ứng dùng ảnh 2D.
- Cạnh tranh tồn/voucher và chống gửi đơn lặp cần xử lý trước production.

## Nguồn từng mã phối màu

| Mã | Tên | Đối tượng | Loại | Nguồn |
|---|---|---|---|---|
| IH4119-011 | Nike Air Max Dn8 | Nam | lifestyle | [Đối chiếu](https://www.nike.com/t/air-max-dn8-mens-shoes-YPsmAOxu/IH4119-011) |
| IH4119-010 | Nike Air Max Dn8 | Nam | lifestyle | [Đối chiếu](https://www.nike.com/t/air-max-dn8-mens-shoes-YPsmAOxu/IH4119-010) |
| IX4837-253 | Nike Air Force 1 '07 | Nam | lifestyle | [Đối chiếu](https://www.nike.com/t/IX4837-253) |
| IX7257-133 | Nike Air Force 1 '07 | Nam | lifestyle | [Đối chiếu](https://www.nike.com/t/IX7257-133) |
| IH0388-001 | Nike V2K Run | Nữ | lifestyle | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/IH0388-001) |
| FD0736-003 | Nike V2K Run | Nữ | lifestyle | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-003) |
| FD0736-118 | Nike V2K Run | Nữ | lifestyle | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-118) |
| FD0736-119 | Nike V2K Run | Nữ | lifestyle | [Đối chiếu](https://www.nike.com/t/v2k-run-womens-shoes-bVNxzR1U/FD0736-119) |
| IO2338-002 | Nike Star Runner Utility | Trẻ em | running | [Đối chiếu](https://www.nike.com/t/star-runner-utility-big-kids-running-shoes-LfxvHb1X/IO2338-002) |
| IO2338-616 | Nike Star Runner Utility | Trẻ em | running | [Đối chiếu](https://www.nike.com/t/star-runner-utility-big-kids-running-shoes-LfxvHb1X/IO2338-616) |
| IU7765-009 | Nike Dunk Low | Trẻ em | lifestyle | [Đối chiếu](https://www.nike.com/t/dunk-low-little-kids-shoes-C6spohtb/IU7765-009) |
| IM7171-301 | Nike Dunk Low | Trẻ em | lifestyle | [Đối chiếu](https://www.nike.com/t/dunk-low-little-kids-shoes-C6spohtb/IM7171-301) |
| CN0149-001 | Nike P-6000 | Unisex | lifestyle | [Đối chiếu](https://www.nike.com/t/p-6000-shoes-nX3hJMZg/CN0149-001) |
| IX7928-486 | Nike P-6000 | Unisex | lifestyle | [Đối chiếu](https://www.nike.com/t/p-6000-shoes-nX3hJMZg/IX7928-486) |
| EG7597 | adidas Yeezy Boost 700 | Unisex | lifestyle | [Đối chiếu](https://kream.co.kr/products/19596) |
| GW0296 | adidas Yeezy Boost 700 | Unisex | lifestyle | [Đối chiếu](https://wethenew.com/products/adidas-yeezy-boost-700-wash-orange) |
| FV5304 | adidas Yeezy Boost 700 | Unisex | lifestyle | [Đối chiếu](https://yesoriginal.com.ua/uk/krossovki-adidas-yeezy-boost-700-black-fv5304) |
| IO3815-600 | Nike Hybrid RN | Nữ | training | [Đối chiếu](https://www.nike.com/t/hybrid-rn-womens-training-shoes-gNDq4Wkp/IO3815-600) |
| II7406-102 | Nike Free Metcon 7 | Nữ | training | [Đối chiếu](https://www.nike.com/t/free-metcon-7-womens-training-shoes-HkPwGaq5/II7406-102) |
| IV5682-001 | Nike Air Rift "Florette" | Nữ | lifestyle | [Đối chiếu](https://www.nike.com/t/air-rift-womens-shoes-W0tQdkXd/IV5682-001) |
| HV8121-301 | Nike ACG Pegasus Trail | Nữ | outdoor | [Đối chiếu](https://www.nike.com/t/acg-pegasus-trail-womens-trail-running-shoes-KO1D9rNK/HV8121-301) |
| IO1485-100 | Nike Mercurial Superfly 11 Academy | Unisex | football | [Đối chiếu](https://www.nike.com/t/mercurial-superfly-11-academy-multi-ground-high-top-soccer-cleats-vT98pOK9/IO1485-100) |
| IM2541-101 | Nike Pegasus Plus 2 | Nam | running | [Đối chiếu](https://www.nike.com/t/pegasus-plus-2-mens-road-running-shoes-p9ePl101/IM2541-101) |
| IF2893-607 | Nike Flex Runner 4 | Trẻ em | running | [Đối chiếu](https://www.nike.com/t/flex-runner-little-kids-shoes-fhDFuBSM/IF2893-607) |
| IM5125-100 | LeBron XXIII | Unisex | basketball | [Đối chiếu](https://www.nike.com/t/lebron-xxiii-shut-up-and-dribble-basketball-shoes-1EPyFJde/IM5125-100) |
| IH7664-003 | Giannis Immortality 4 | Trẻ em | basketball | [Đối chiếu](https://www.nike.com/t/giannis-immortality-4-little-kids-shoes-oxI1QKUr/IH7664-003) |
