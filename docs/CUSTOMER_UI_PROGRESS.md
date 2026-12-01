> **Bản ghi lịch sử UI đầu tiên**, không phải TODO hiện tại. Trạng thái mới trên `main`: [Gentle Step](GENTLE_STEP_RELEASE.md), slogan mới, hai video gốc và 26 phối màu/16 mẫu/72 ảnh. Xem [TODO hiện tại](../TODO.md) cho phần đã làm và còn thiếu; các checklist bên dưới mô tả thời điểm cũ.

# Customer UI — bản đầu tiên, 01/12/2026

## Hướng đã chốt

Lấy video tham khảo thứ hai (`pinsave-video (1).mp4`) làm hướng chính: nền tối, sản phẩm làm trung tâm, bố cục editorial, chuyển mẫu và cảnh cận chi tiết. Người dùng xem cửa hàng tự do; khi thanh toán mới đăng nhập hoặc tạo tài khoản. Giữ các nhóm Nam, Nữ, Trẻ em và Unisex.

## Đã triển khai

- [x] Xây lại trang chủ với sân khấu ba mẫu giày thật, chuyển mẫu tự động/thủ công, chuyển động nghiêng nhẹ và nút dừng.
- [x] Nút “Khám phá cửa hàng” dẫn tới các nhóm sản phẩm; “Xem tất cả giày” mở danh sách mà không yêu cầu đăng nhập.
- [x] Các phần editorial, nhóm đối tượng, thể thao, thương hiệu, sản phẩm nổi bật và hàng mới.
- [x] Đặt lại hai video Adidas/Nike đang có vào hai phần riêng; tải khi tới vùng xem, tắt tiếng và dừng khi ra ngoài vùng xem/tab bị ẩn. Có nút phát/dừng.
- [x] Thiết kế lại đăng nhập/đăng ký: ảnh giày lớn, form có nhãn rõ, hiện/ẩn mật khẩu, trạng thái gửi và thông báo lỗi.
- [x] Bảo vệ GET và POST thanh toán bằng quyền Customer; giữ returnUrl giữa hai form và quay lại sau khi xác thực.
- [x] Áp dụng nền, chữ, header/footer và card thống nhất cho giao diện Customer; có bố cục điện thoại, liên kết bỏ qua điều hướng và chế độ giảm chuyển động.

## Đã kiểm tra

- `dotnet build`: thành công, 0 lỗi và 0 cảnh báo biên dịch.
- Xem bằng trình duyệt ở desktop 1440×1000 và điện thoại 390×844; form không tràn chiều ngang.
- Chuyển mẫu giày và nút dừng phản hồi; video Adidas tải và giải mã thành công (readyState 4).
- Kiểm thử HTTP trên database riêng `SneakerHubCustomerUiQa`: khách vào checkout được đưa tới login; đăng ký giữ returnUrl; giỏ khách nhận sản phẩm; đăng ký quay lại checkout và giữ sản phẩm; đăng nhập quay lại checkout và giữ giỏ; từ chối returnUrl ngoài website.
- Không tạo đơn hoặc thực hiện thanh toán trong kiểm thử.

## Cần làm tiếp để hoàn thành toàn bộ Customer

- [ ] Duyệt và thay ảnh của từng SKU/màu/đối tượng. Dữ liệu seed hiện vẫn có ảnh minh họa dùng lại và tên mẫu giả lập, đặc biệt nhóm trẻ em. Ba ảnh showcase mới chưa phải dữ liệu tồn kho và chưa có nút mua trực tiếp.
- [ ] Thiết kế sâu lại danh sách/lọc, chi tiết sản phẩm, giỏ hàng, checkout, tài khoản/địa chỉ, tra cứu và lịch sử đơn theo cùng hệ giao diện; bản này mới áp dụng lớp giao diện chung cho các trang đó.
- [ ] Chuyển cảnh gắn với cuộn và nhiều góc chụp đúng cùng một mẫu; bản đầu dùng ảnh 2D nghiêng/chuyển mẫu, chưa có mô hình giày xoay 360°.
- [ ] Duyệt lại hình cover Nam/Nữ/Trẻ em với ảnh đúng đối tượng thay cho ảnh thương hiệu có sẵn.
- [ ] Rà soát quyền xem trang thành công/tra cứu đơn và dữ liệu cá nhân trước triển khai thật.
- [ ] Rà soát cơ chế seed đang chạy mỗi lần khởi động (có thể cập nhật lại giá/tồn kho demo).
- [ ] Kiểm tra Safari/iOS, bàn phím, giảm chuyển động, lỗi video và hiệu năng bằng thiết bị thật.

## Sau Customer

- [ ] Staff: nhận hội thoại hỗ trợ và trả lời theo nhiệm vụ, xem thông tin đơn trong phạm vi được cấp.
- [ ] Admin: quản lý sản phẩm/ảnh/tồn kho, đơn hàng, tài khoản và phân quyền; chưa triển khai trong bản này.
- [ ] AI Google: chỉ hỗ trợ hỏi đáp sản phẩm/chính sách đã có dữ liệu, chuyển staff khi không đủ thông tin; không tự đổi đơn/giá/tồn kho. Cần kiểm tra quota/chi phí tại thời điểm tích hợp, chưa thể cam kết miễn phí không giới hạn.

## Media mới

Ảnh lấy từ CDN Nike chính thức, dùng làm hình trình diễn tham khảo. Việc tải được không xác nhận giấy phép thương mại. Xác minh quyền sử dụng trước phát hành công khai.

| File | Mẫu / nguồn đối chiếu |
|---|---|
| `wwwroot/images/showcase/dn8.webp` | [Nike Air Max Dn8 — IH4119-011](https://www.nike.com/t/air-max-dn8-mens-shoes-YPsmAOxu/IH4119-011) |
| `wwwroot/images/showcase/air270.webp` | [Nike Air Max 270 — AH8050-100](https://www.nike.com/t/air-max-270-mens-shoe-KkLcGR/AH8050-100) |
| `wwwroot/images/showcase/p6000.webp` | [Nike P-6000 — CN0149-001](https://www.nike.com/t/p-6000-shoes-nX3hJMZg/CN0149-001) |

CDN image IDs lần lượt: `1297bf15-b0fb-4dbd-a45e-25b362df01be`, `awjogtdnqxniqqk0wpgf`, `fb1addb3-4a0e-42b3-ba15-70ba134f2bd3`. Bản tối ưu WebP rộng 1600px, giữ nền trong suốt. Hai video đã có sẵn trong dự án, không phải hai video tham khảo người dùng gửi.
