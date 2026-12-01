# TODO và trạng thái thực tế SneakerHub

Cập nhật: **01/12/2026, giờ Việt Nam**. Nhánh bàn giao chính: **`main`**, repository public [Khiemnh158/SneakerHub](https://github.com/Khiemnh158/SneakerHub).

`[x]` nghĩa là đã thực hiện đúng nội dung của mục đó. Chức năng có code không đồng nghĩa đã nghiệm thu mọi tình huống. Kết quả chạy thực tế được tách riêng ở phần kiểm thử; những kiểm thử đó thực hiện trong các phiên phát triển trước lần đồng bộ tài liệu này.

## 1. Đã làm — UI và dữ liệu Customer

- [x] Xây lại giao diện Customer: trang chủ, danh sách, chi tiết, giỏ, checkout, đăng nhập/đăng ký, hồ sơ/địa chỉ/mật khẩu, wishlist, đơn hàng, tra cứu và hỗ trợ.
- [x] Giữ slogan chính xác: **Not just shoes, but every gentle step.**
- [x] Trang mở đầu giới thiệu giày bằng carousel ba mẫu, chuyển vị trí/kích thước/độ mờ và chữ đồng bộ; có kéo ngang, điều khiển thủ công, dừng tự chuyển và giảm chuyển động.
- [x] Khách bấm “Tham khảo shop trước” để xem cửa hàng tự do; checkout yêu cầu đăng nhập/tạo tài khoản, giữ giỏ và quay lại checkout sau xác thực.
- [x] Giữ nguyên hai video Adidas/Nike đã có trong shop; không thay file. Có poster, tải khi cần, dừng/phát và bật/tắt âm.
- [x] Giữ tab Nam, Nữ, Trẻ em; thêm tab Unisex riêng. Hai hàng bộ lọc tách đối tượng và công năng.
- [x] Có 6 loại: đi hằng ngày, chạy bộ, tập luyện, bóng đá, bóng rổ, địa hình; giữ tìm kiếm, lọc thương hiệu/size/giá, sắp xếp và phân trang **12 sản phẩm/trang**.
- [x] Danh mục đang hiển thị 26 phối màu thuộc 16 mẫu, 72 ảnh: 5 nam, 8 nữ, 6 trẻ em, 7 unisex. Có nguồn đối chiếu từng mã trong [release notes](docs/GENTLE_STEP_RELEASE.md).
- [x] Đổi ảnh đại diện Nam/Nữ/Trẻ em sang ba mẫu khác nhau; thêm mẫu nữ và trẻ em đúng đối tượng, không dùng một ảnh lặp cho cả ba nhóm.
- [x] Card ghi nhãn đối tượng; trang chủ nhóm theo tên mẫu để giảm lặp các phối màu; trang chi tiết đổi màu bằng record thực.
- [x] Căn thẳng nhãn menu; ô tìm kiếm rộng hơn trên desktop, có hàng riêng ở màn hình nhỏ.
- [x] Nút sáng/tối lưu lựa chọn, mặc định theo hệ thống. Sửa ảnh bị đen do hòa màu trong dark mode; giữ ảnh sáng và sửa chữ/link chìm trên nền tối.
- [x] Ngừng hiển thị danh mục demo cũ có ảnh không khớp một lần; không xóa đơn, biến thể hoặc lịch sử. Chặn checkout sản phẩm đã ngừng bán.
- [x] Seed bổ sung dữ liệu mới, không ghi đè giá/tồn đã chỉnh và không tự nạp lại tồn kho khi khởi động.
- [x] Bảo vệ trang đặt hàng thành công bằng đăng nhập Customer và kiểm tra chủ sở hữu đơn.
- [x] Đưa các commit UI/catalog/theme từ nhánh tính năng vào lịch sử `main` bằng fast-forward; giữ lịch sử Git.

## 2. Chức năng đã có code — cần nghiệm thu thêm

| Nhóm | Đã có trong source | Phần còn phải kiểm tra |
|---|---|---|
| Tài khoản | Đăng ký/đăng nhập/đăng xuất, hash mật khẩu, cookie, returnUrl nội bộ, merge giỏ | Lỗi nhập liệu, nhớ đăng nhập, phiên hết hạn, chống thử mật khẩu |
| Hồ sơ | Cập nhật thông tin, thêm/xóa/đặt địa chỉ mặc định, đổi mật khẩu | Kiểm thử đầy đủ các POST và giới hạn dữ liệu theo tài khoản |
| Giỏ/voucher | Thêm/xóa/đổi số lượng/biến thể, tính tiền và áp voucher | Hết hàng, đổi giá, giới hạn voucher, thao tác đồng thời |
| Đặt hàng | Checkout thành viên, tính lại tiền, tạo đơn, trừ tồn | Gửi lặp, hai khách mua SKU cuối, lỗi giữa quá trình lưu |
| Đơn hàng | Lịch sử/chi tiết cá nhân, hủy đơn chờ xác nhận, hoàn tồn, tra cứu mã + điện thoại | Hủy đồng thời, hoàn tồn đúng một lần, rate limit tra cứu, truy cập chéo tài khoản |
| Wishlist/review | Lưu yêu thích; đánh giá khi đã mua và đơn hoàn thành | Toàn bộ thao tác ghi, kiểm duyệt; chưa có Staff hoàn thành đơn bằng luồng vận hành |
| Vận chuyển | Ước tính bằng bảng quy ước và ngưỡng freeship | Chốt phí thật hoặc tích hợp đơn vị vận chuyển |
| Hỗ trợ | Các trang chính sách/hướng dẫn tĩnh | Chưa có hội thoại trực tiếp hoặc AI |

## 3. Đã kiểm thử thực tế

- [x] Restore/build bằng SDK 9.0.316: **0 lỗi, 0 cảnh báo** ở lần build source gần nhất. Kiểm tra cú pháp `gentle-step.js` thành công.
- [x] Website chạy với SQL LocalDB, database chính `WebDayTheThaoDb`, địa chỉ `http://localhost:5073`.
- [x] HTTP các trang Customer, phân trang/sắp xếp, tài nguyên trang chủ và hai video; xem desktop và responsive bằng Edge.
- [x] Database riêng `SneakerHubGentleUiQa`: giỏ khách → đăng ký → quay về checkout → tạo đơn COD QA → trừ đúng số lượng tồn.
- [x] Checkout của khách chuyển về login; returnUrl ngoài website bị từ chối; trang success yêu cầu xác thực. Điều kiện chủ đơn có trong code, vẫn cần bổ sung ca thử chéo hai tài khoản.
- [x] Kết quả từng nhóm đối tượng/từng loại và các trang phân trang khớp JSON; tìm theo mã và link giữ size/giá/từ khóa khi đổi bộ lọc.
- [x] 26 trang chi tiết trả về đúng mã/ảnh; 72 ảnh giải mã được, ảnh chính không trùng hash giữa Nam/Nữ/Trẻ em.
- [x] Hash hai video gốc không thay đổi; seed đã kiểm tra không tự tăng lại tồn đã bị trừ sau khi khởi động lại.
- [x] Kiểm tra trực quan header, ô tìm kiếm, nút theme/lưu sau tải lại, ảnh ba nhóm/card/gallery và form đăng nhập ở dark mode.
- [ ] Chưa có bộ test tự động tái lập và CI trong repository; các script QA đã chạy cục bộ chưa phải test suite được bàn giao.
- [ ] Chưa nghiệm thu toàn bộ nghiệp vụ, đa trình duyệt, thiết bị iOS/Safari thật hoặc đo hiệu năng đạt chỉ tiêu.

## 4. Chưa làm — ưu tiên tiếp theo

### P0 — ổn định Customer và dữ liệu

- [ ] Nhập giá, dải size, tồn kho thật cho từng SKU; dữ liệu hiện tại là demo, không phải hàng đã được chủ shop xác nhận.
- [ ] Hoàn thiện chống gửi đơn lặp và cạnh tranh tồn/voucher/hủy đơn; bảo đảm không bán vượt tồn hoặc hoàn tồn hai lần.
- [ ] Bổ sung test quyền sở hữu đơn, CSRF và ID dữ liệu ở mọi thao tác ghi; rate limit đăng nhập/tra cứu.
- [ ] Kiểm thử đầy đủ hồ sơ/địa chỉ/mật khẩu, voucher, wishlist, review, hủy đơn, lỗi hết hàng và lỗi dữ liệu.
- [ ] Chuyển từ `EnsureCreated` sang migrations khi đổi schema, có backup/restore; không xóa database người dùng để cập nhật.
- [ ] Kiểm tra thiết bị thật, bàn phím/focus, reduced-motion, video lỗi mạng và hiệu năng ảnh/video.
- [ ] Xác nhận quyền sử dụng media và nội dung thương mại trước phát hành bán hàng.

### P1 — Admin, Staff và chat hỗ trợ

- [ ] Tài khoản nội bộ, role/policy Admin/Staff, route/layout riêng và kiểm tra quyền ở server. Hiện đăng nhập chỉ cấp role Customer.
- [ ] Admin: quản lý danh mục, thương hiệu, sản phẩm/ảnh/biến thể/giá/tồn; khách hàng/nhân viên/quyền và nhật ký thay đổi. Chưa có màn hình hoặc API quản trị.
- [ ] Chat Customer ↔ Staff: tạo hội thoại, hàng đợi nhận hỗ trợ, gửi/nhận/lưu tin, trạng thái xử lý và chuyển người phụ trách.
- [ ] Giới hạn Staff vào nhiệm vụ hỗ trợ và dữ liệu cần thiết; Admin giám sát/chuyển hỗ trợ theo quyền, không tự mở thêm quyền sửa giá/tồn/tài khoản cho Staff.
- [ ] Kiểm thử người dùng chỉ xem hội thoại của mình; nhân viên truy cập đúng phạm vi. Chưa có hệ thống chat/realtime.
- [ ] Các nghiệp vụ Staff xử lý đơn/đóng gói/vận đơn trong [kế hoạch đề xuất](DEVELOPMENT_PLAN.md) chưa triển khai và cần chốt phạm vi trước khi làm.

### P2 — AI Google trong phạm vi hỗ trợ

- [ ] Tích hợp Google/Gemini phía server; kiểm tra gói miễn phí, quota và giới hạn tại thời điểm triển khai, không cam kết miễn phí không giới hạn.
- [ ] Chỉ trả lời theo sản phẩm/chính sách/dữ liệu được phép; thiếu thông tin thì nói rõ và chuyển Staff.
- [ ] Không cho AI tự đổi giá, tồn kho, quyền, đơn hoặc quyết định hoàn tiền; không tự bịa tình trạng đơn hay khả năng còn hàng.
- [ ] Giữ API key ngoài Git, kiểm soát dữ liệu cá nhân, rate limit và xử lý hết quota/mất dịch vụ.

### P2 — thanh toán, vận chuyển và phát hành

- [ ] QR/MoMo/thẻ/chuyển khoản: hiện là mô phỏng hoặc lựa chọn trong source, chưa tích hợp cổng giao dịch/đối soát thật. Luồng đã thử là **đặt đơn COD QA**, không phải giao nhận/thu tiền thật.
- [ ] Tách trạng thái thanh toán, làm sandbox/webhook có kiểm chứng và chống xử lý lặp khi tích hợp cổng.
- [ ] Phí ship/vận đơn thật, CI build/test, staging, cấu hình secrets/HTTPS/log/backup và triển khai production.
- [ ] Chưa có model 3D xoay 360°; chuyển động hiện tại dùng ảnh 2D. Cần asset 3D hoặc chuỗi ảnh phù hợp nếu phát triển tiếp.

## 5. Tài liệu đi kèm

- [README](README.md): cách chạy, nội dung hiện tại trên `main`.
- [Release Gentle Step](docs/GENTLE_STEP_RELEASE.md): UI, nguồn ảnh, kiểm tra và giới hạn.
- [Kế hoạch phát triển](DEVELOPMENT_PLAN.md): đề xuất chi tiết; mục chưa đánh dấu chưa được triển khai, quyền ngoài support cần chốt trước.
- [Bàn giao kỹ thuật](CODEX_HANDOFF.md): vị trí source, môi trường và lưu ý khi tiếp tục.
- [Lịch sử UI đầu tiên](docs/CUSTOMER_UI_PROGRESS.md): chỉ là bản ghi giai đoạn trước, không thay cho trạng thái hiện tại ở đây.
