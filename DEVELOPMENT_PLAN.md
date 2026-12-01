# Kế hoạch phát triển SneakerHub

Cập nhật ngày 01/12/2026. Source hiện tại đã được bàn giao trên `main`; [TODO](TODO.md) là bảng trạng thái chính. Đây là backlog đề xuất dựa trên source V7.1.4 và định hướng của chủ dự án; không phải danh sách tính năng đã hoàn thành. Chức năng chưa đánh dấu chỉ là kế hoạch, chưa triển khai hoặc chưa nghiệm thu đúng phạm vi ghi trong mục đó.

Phạm vi ưu tiên mới: Customer → phân quyền/Admin → chat Staff hỗ trợ đúng nhiệm vụ → AI Google hỏi đáp theo dữ liệu và chuyển Staff. Các mục nhân viên vận hành đơn dưới đây là đề xuất bổ sung cần chốt trước triển khai, không tự mở rộng quyền Staff từ vai trò support.

## 1. Điểm xuất phát

- Chủ dự án xác nhận hiện có luồng đăng nhập và giao diện khách hàng.
- Đã thiết kế lại UI Customer và bổ sung catalog đúng ảnh/đối tượng. Có mã sản phẩm, giỏ, đặt hàng, lịch sử, địa chỉ, voucher, wishlist và đánh giá. Đã thử luồng giỏ khách → đăng ký → COD QA với database riêng; vẫn cần nghiệm thu các tình huống lỗi, quyền và thao tác đồng thời.
- `AccountController.SignIn` hiện luôn cấp role `Customer`. Chưa có tài khoản Admin/Staff, role store, policy cho nhân viên hoặc giao diện nội bộ.
- `Program.cs` chỉ map route MVC mặc định; chưa cấu hình route Area quản trị.
- `ApplicationDbContext` hiện chứa Customer, Address, Product, ProductVariant, ProductImage, Brand, Category, Cart, CartItem, Order, OrderItem, Wishlist, Review, Voucher.
- Đã có enum trạng thái đơn: `ChoXacNhan`, `DangXuLy`, `DangGiao`, `HoanThanh`, `DaHuy`. Chưa có nghiệp vụ nhân viên chuyển trạng thái; do đó điều kiện đánh giá sau khi hoàn thành chưa có luồng vận hành đầy đủ.
- PaymentMethod có COD, BankTransfer, BankQr, MoMo, Card. Enum và QR demo chưa chứng minh có kết nối cổng thanh toán hoặc đối soát.

## 2. Ma trận quyền đề xuất

Đây là thiết kế cần áp dụng ở server, không chỉ ẩn menu.

| Chức năng | Khách/Customer | Staff | Admin |
| --- | --- | --- | --- |
| Duyệt/tìm sản phẩm | Có | Có thể xem | Có thể xem |
| Hồ sơ, địa chỉ, giỏ, đơn cá nhân | Chỉ dữ liệu của mình; khách tra cứu có xác minh | Không mặc định được truy cập mọi hồ sơ | Theo quyền quản lý khách hàng |
| Danh sách/chi tiết đơn vận hành | Không | Có, giới hạn dữ liệu cần xử lý | Có |
| Xác nhận, đóng gói, giao, hoàn thành đơn | Không | Có theo quy tắc trạng thái | Có, kèm audit |
| Xem tồn kho theo SKU | Theo trạng thái bán hàng | Có | Có |
| Điều chỉnh tồn, giá, danh mục/sản phẩm | Không | Mặc định không | Có |
| Quản lý tài khoản/role nhân viên | Không | Không | Có |
| Voucher, nội dung trang chủ, báo cáo | Chỉ sử dụng nội dung công khai | Chỉ khi được cấp quyền cụ thể | Có |
| Xem nhật ký quản trị | Không | Giới hạn công việc của mình nếu cần | Có |

## 3. Giai đoạn A — tài khoản nội bộ và phân quyền (P0)

- [ ] Chốt mô hình user: ASP.NET Core Identity hoặc tài khoản nội bộ riêng; thiết kế liên kết Customer để không làm mất tài khoản hiện có.
- [ ] Tạo migration nâng cấp schema và phương án sao lưu/khôi phục; xử lý chuyển đổi từ `EnsureCreated`, không xóa DB để cập nhật schema.
- [ ] Tạo role Customer, Staff, Admin và policy theo thao tác. Không cho form đăng ký khách tự truyền role.
- [ ] Bootstrap Admin bằng cấu hình/secret ngoài Git; không commit tài khoản hoặc mật khẩu mặc định dùng thật.
- [ ] Đăng nhập nội bộ, đăng xuất, khóa tài khoản, quản lý phiên; xác định cách vô hiệu hóa cookie khi đổi quyền/khóa user.
- [ ] Thêm Area `Admin`, `Staff`, route tương ứng và layout/menu riêng.
- [ ] Bảo vệ controller/action bằng role/policy; giới hạn tài nguyên theo chủ sở hữu hoặc phạm vi công việc.
- [ ] Chặn brute force/rate limit đăng nhập; thiết kế quên mật khẩu bằng token hết hạn và email khi triển khai dịch vụ email.

Nghiệm thu: khách và Customer không vào được URL Admin/Staff khi truy cập trực tiếp; Staff không gọi được action chỉ dành cho Admin; khóa tài khoản/thu hồi role có tác dụng theo chính sách phiên đã định; POST có CSRF protection; không có thao tác ghi qua GET.

## 4. Giai đoạn B — Admin quản lý cửa hàng (P1)

- [ ] Dashboard: số đơn theo trạng thái, doanh thu theo định nghĩa thanh toán/hoàn thành, sản phẩm gần hết hàng; hỗ trợ lọc khoảng ngày.
- [ ] CRUD Brand/Category: tên, slug duy nhất, thứ tự, bật/tắt; ngăn xóa làm hỏng sản phẩm đang liên kết.
- [ ] CRUD Product: tên, mô tả, giới tính/môn thể thao, giá gốc/sale, danh mục, thương hiệu, nổi bật/mới/bán chạy, trạng thái hiển thị.
- [ ] Biến thể SKU theo màu/size: SKU duy nhất, phụ thu, tồn kho; ngăn số lượng/giá âm và cấu hình trùng không hợp lệ.
- [ ] Upload và sắp xếp ảnh sản phẩm: giới hạn kích thước/định dạng, tên file an toàn, ảnh chính và ảnh theo màu; xử lý ảnh không còn dùng.
- [ ] Tồn kho: nhập/điều chỉnh có lý do, người thao tác, thời gian; lưu lịch sử thay vì chỉ sửa số tồn.
- [ ] Quản lý đơn: tìm/lọc/phân trang, chi tiết, trạng thái, lịch sử xử lý, vận chuyển, xử lý ngoại lệ có lý do.
- [ ] Quản lý Customer: tìm kiếm, trạng thái hoạt động; giới hạn dữ liệu cá nhân hiển thị và ngăn xem hash mật khẩu.
- [ ] Quản lý Staff/Admin: tạo, khóa, cấp/thu hồi quyền; ngăn tự khóa/xóa Admin cuối cùng.
- [ ] Voucher: thời hạn, loại giảm, mức tối đa, đơn tối thiểu, giới hạn lượt, chỉ thành viên, bật/tắt; xác minh đồng thời khi dùng.
- [ ] Kiểm duyệt review: danh sách, ẩn/hiện, lý do; rà lại truy vấn hiển thị theo `IsApproved` trước khi coi đã có kiểm duyệt.
- [ ] Nội dung trang chủ: banner/campaign, liên kết, thứ tự, bật/tắt; xác minh quyền sử dụng ảnh/video trước phát hành.
- [ ] Audit log các thay đổi quyền, giá, tồn, đơn và voucher; log không chứa mật khẩu/token hoặc thông tin cá nhân thừa.

Nghiệm thu: thao tác Admin cập nhật đúng UI khách hàng; dữ liệu sai có thông báo rõ; dữ liệu đã thuộc đơn giữ được lịch sử giá/tên/biến thể; có phân trang và kiểm tra quyền phía server.

## 5. Giai đoạn C — Staff vận hành đơn (P1)

- [ ] Dashboard hàng đợi: chờ xác nhận, đang xử lý, đang giao; lọc ngày/mã đơn/điện thoại theo nhu cầu công việc.
- [ ] Chi tiết đơn đủ dữ liệu giao hàng, SKU/size/màu/số lượng, tiền, ghi chú và lịch sử; giới hạn dữ liệu khách không cần thiết.
- [ ] Xác nhận đơn, đóng gói, bàn giao giao hàng; ghi người xử lý và thời gian từng bước.
- [ ] Ghi đơn vị vận chuyển, mã vận đơn và ghi chú nội bộ; tách ghi chú nội bộ khỏi nội dung khách nhìn thấy.
- [ ] Hoàn thành đơn khi đủ bằng chứng giao nhận; điều này mở điều kiện review đã mua.
- [ ] Hủy đơn theo trạng thái/quyền được cấp, có lý do; hoàn tồn và xử lý lượt voucher đúng một lần.
- [ ] Xem tồn SKU để tư vấn; quyền nhập/điều chỉnh tồn chỉ bổ sung nếu chủ dự án chốt phạm vi.
- [ ] Tài khoản cá nhân/đổi mật khẩu; Staff không được tự nâng quyền, sửa giá hoặc tạo nhân viên.

Luồng dự kiến: `ChoXacNhan → DangXuLy → DangGiao → HoanThanh`. Nhánh `DaHuy` cần chốt cho từng trạng thái; không tự cho hủy đơn đã giao hoặc hoàn thành. Đổi trả/hoàn tiền nên là nghiệp vụ riêng nếu được bổ sung, vì enum hiện chưa biểu diễn các trạng thái đó.

Nghiệm thu: chuyển trạng thái sai bị từ chối ở server; hai nhân viên thao tác đồng thời không gây cập nhật mất dữ liệu; bấm gửi lặp không hoàn tồn hoặc ghi thanh toán hai lần; khách nhìn thấy trạng thái đã cập nhật.

## 6. Hoàn thiện phía khách hàng và nghiệp vụ (P0/P2)

- [ ] Kiểm thử đăng ký/đăng nhập/đăng xuất, returnUrl nội bộ, nhớ đăng nhập, cập nhật hồ sơ, địa chỉ và đổi mật khẩu.
- [ ] Kiểm thử lọc kết hợp/phân trang, biến thể hết hàng, thay đổi giá/tồn sau khi thêm giỏ và merge giỏ khách khi đăng nhập.
- [ ] Checkout: tính lại giá/voucher/ship ở server, xác thực dữ liệu, chống gửi lặp và xử lý cạnh tranh tồn kho.
- [x] `/Checkout/Success` yêu cầu role Customer và lọc theo chủ đơn; khách checkout được chuyển về đăng nhập. Đã kiểm tra chặn người chưa đăng nhập. Ca thử hai tài khoản xem đơn chéo còn nằm trong TODO kiểm thử quyền.
- [ ] Đơn của Customer chỉ chủ sở hữu xem/hủy; tra cứu khách phải có xác minh và rate limit phù hợp.
- [ ] Tách trạng thái thanh toán khỏi trạng thái đơn; bổ sung Payment/Transaction nếu cần, mã tham chiếu và đối soát.
- [ ] Chọn cổng thanh toán và làm sandbox, webhook có kiểm chứng, idempotency, xử lý thất bại/hủy/hoàn tiền trước dùng thật.
- [ ] Chốt bảng phí ship thực tế hoặc tích hợp đơn vị vận chuyển; bảng khoảng cách hiện tại chỉ là quy ước demo.
- [ ] Chat trực tiếp Customer–Staff/Admin: hội thoại/tin nhắn, hàng đợi nhận hỗ trợ, người phụ trách, trạng thái và phân quyền; hiện mới có trang hỗ trợ tĩnh.
- [ ] Google/Gemini support: dùng dữ liệu sản phẩm/chính sách được phép, thiếu thông tin chuyển Staff; không tự thay đơn/giá/tồn hoặc bịa thông tin. Kiểm tra quota/gói miễn phí khi tích hợp; API key ở server, ngoài Git.
- [ ] Kiểm thử mobile, bàn phím, thông báo lỗi, trạng thái rỗng/loading; tối ưu ảnh/video và reduced-motion.

## 7. Dữ liệu và kỹ thuật cần bổ sung

Các entity dưới đây là đề xuất, chưa có trong DbContext hiện tại: user/role nội bộ, OrderStatusHistory, InventoryMovement, AuditLog, PaymentTransaction, thông tin Shipment. Cần thiết kế khóa ngoại, chỉ mục, concurrency token và chính sách lưu trữ trước migration.

`SaveChangesAsync()` có transaction cho một lần lưu nhưng chưa đủ ngăn hai request cùng đọc tồn cũ rồi ghi đè. Cần cơ chế concurrency/điều kiện cập nhật và retry thích hợp cho tồn kho, voucher, hủy đơn, mã đơn và chuyển trạng thái.

- [ ] Test tự động có ý nghĩa cho phân quyền, quyền sở hữu đơn, phí ship/voucher và cạnh tranh tồn.
- [ ] Integration test Admin cập nhật sản phẩm → Customer thấy thay đổi; Staff hoàn thành đơn → Customer được đánh giá.
- [ ] CI restore/build/test; không công bố có test nếu mới build.
- [ ] Cấu hình staging/production: SQL Server, migrations, HTTPS, secrets, Data Protection keys, log và backup/restore.
- [ ] Chọn phiên bản .NET/EF mục tiêu và kiểm tra vòng đời hỗ trợ trước triển khai; hiện source dùng .NET/EF 9.
- [ ] Rà giấy phép thư viện, ảnh/video, thông tin demo trước phát hành.

## 8. Checklist nghiệm thu mốc MVP

- [ ] Website khởi động và seed/migration chạy trên DB demo riêng, có hướng dẫn tái lập.
- [ ] Customer đăng ký → đăng nhập → tìm/chọn biến thể → giỏ → đặt hàng → xem đơn.
- [ ] Admin tạo sản phẩm/biến thể/ảnh và nhập tồn; Customer đặt mua được đúng giá/tồn.
- [ ] Staff xác nhận → xử lý → giao → hoàn thành; Customer xem được lịch sử và đánh giá.
- [ ] Test hủy đúng/sai trạng thái, hoàn tồn một lần, voucher hết hạn/hết lượt, hai người mua SKU cuối.
- [ ] Test truy cập chéo role và xem đơn người khác đều bị chặn; không lộ thông tin qua trang success.
- [ ] Build/test đạt; có bảng kết quả ghi ngày, môi trường, người kiểm tra và lỗi còn mở.
- [ ] README/TODO khớp thực tế và source GitHub khớp commit local.

Thứ tự triển khai: A → B (sản phẩm/tồn kho) → C (đơn hàng) → thanh toán/vận chuyển → kiểm thử toàn hệ thống → chuẩn bị triển khai. Phạm vi đổi trả, email, báo cáo nâng cao và phân công đơn chi tiết cần chủ dự án chốt khi bắt đầu hạng mục.
