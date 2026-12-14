# RAG Corpus 02 - Target Application Context

Nguồn ngữ cảnh kiểm thử: hành vi UI và cấu trúc trang SauceDemo cần được xác minh khi thực thi.

## Các trang và thành phần mục tiêu
- Login: username, password, Login button, vùng hiển thị thông báo lỗi.
- Inventory: danh sách sản phẩm, tên, mô tả, giá, dropdown sort, nút Add to cart, liên kết cart.
- Product detail: tên, mô tả, giá, nút Back to products.
- Cart: danh sách mặt hàng, nút Remove, nút Checkout.
- Checkout: thông tin người mua, trang Overview, nút Finish và trang Complete.

## Tài khoản demo được dùng trong bài
- standard_user / secret_sauce: luồng đăng nhập chuẩn.
- locked_out_user / secret_sauce: luồng tài khoản bị khóa.
- Sai và trống: dữ liệu âm để kiểm tra validation.

## Giới hạn cần phản ánh
- Đề yêu cầu Register nhưng giao diện SauceDemo không có chức năng đăng ký tài khoản công khai. Cần xác minh trực tiếp trên UI và ghi N/A/ngoài phạm vi thay vì tạo test giả cho một màn hình không tồn tại.
- Dữ liệu và selector có thể thay đổi; phải chạy test trên website trước khi kết luận.
- Đây là dữ liệu demo, không thực hiện thanh toán tiền thật.

## Metadata
- ID: SRC-APP-02
- Loại: mô tả đối tượng kiểm thử
- Dùng để: tạo test scenario, risk và test oracle; cần xác minh khi chạy.
