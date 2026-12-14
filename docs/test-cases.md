# TEST CASES - SauceDemo

**Quy ước:** Priority H = cao, M = trung bình. Kết quả mong đợi là oracle để đối chiếu. Trạng thái ban đầu là Not Run cho tới khi thực thi thật.

| ID | Module | Tiền điều kiện | Bước thực hiện | Dữ liệu | Kết quả mong đợi | Priority |
|---|---|---|---|---|---|---|
| TC-REG-001 | Register | Mở trang chủ | Quan sát trang login và các liên kết; tìm luồng tạo tài khoản | N/A | Không có form/luồng đăng ký công khai; đánh dấu N/A theo phạm vi sản phẩm, không phải lỗi | M |
| TC-REG-002 | Register | Không có chức năng Register | Thử xác định đường dẫn đăng ký qua UI điều hướng hiện có, không tự đoán URL | N/A | Không thể đăng ký tài khoản từ UI demo; ghi rõ giới hạn trong báo cáo | M |
| TC-LOG-001 | Login | Ở trang login | Nhập standard_user/secret_sauce; nhấn Login | standard_user / secret_sauce | Chuyển đến inventory.html | H |
| TC-LOG-002 | Login | Ở trang login | Nhập locked_out_user/secret_sauce; nhấn Login | locked_out_user / secret_sauce | Hiện thông báo tài khoản bị khóa; không vào inventory | H |
| TC-LOG-003 | Login | Ở trang login | Nhập username/password sai; nhấn Login | wrong_user / wrong_password | Hiện thông báo thông tin đăng nhập không khớp | H |
| TC-LOG-004 | Login | Ở trang login | Để trống cả hai trường; nhấn Login | empty / empty | Hiện thông báo Username is required | H |
| TC-LOG-005 | Login | Ở trang login | Để trống username, nhập password; nhấn Login | empty / secret_sauce | Hiện thông báo Username is required | M |
| TC-LOG-006 | Login | Ở trang login | Nhập username, để trống password; nhấn Login | standard_user / empty | Hiện thông báo Password is required | M |
| TC-PL-001 | Product List | Đăng nhập thành công | Mở inventory | standard_user | Hiển thị đúng 6 sản phẩm | H |
| TC-PL-002 | Product List | Ở inventory | Kiểm tra tên từng sản phẩm | N/A | Tên sản phẩm hiển thị, không rỗng, không trùng bất thường | H |
| TC-PL-003 | Product List | Ở inventory | Kiểm tra giá từng sản phẩm | N/A | Có 6 giá, định dạng tiền tệ hợp lệ, giá lớn hơn 0 | H |
| TC-PL-004 | Product List | Ở inventory | Kiểm tra mô tả từng sản phẩm | N/A | Có 6 mô tả, không rỗng | M |
| TC-PL-005 | Product List | Ở inventory | Chọn Name (A to Z) | az | Tên sắp xếp tăng dần theo alphabet | H |
| TC-PL-006 | Product List | Ở inventory | Chọn Name (Z to A) | za | Tên sắp xếp giảm dần theo alphabet | H |
| TC-PL-007 | Product List | Ở inventory | Chọn Price (low to high) | lohi | Giá sắp xếp tăng dần | H |
| TC-PL-008 | Product List | Ở inventory | Chọn Price (high to low) | hilo | Giá sắp xếp giảm dần | H |
| TC-PD-001 | Product Detail | Ở inventory | Chọn tên một sản phẩm | Sản phẩm đầu tiên | Mở trang chi tiết đúng sản phẩm đã chọn | H |
| TC-PD-002 | Product Detail | Ở trang chi tiết | Đối chiếu tên, giá, mô tả | Sản phẩm đã chọn | Tên/giá/mô tả khớp với thẻ sản phẩm ở danh sách | H |
| TC-PD-003 | Product Detail | Ở trang chi tiết | Nhấn Back to products | N/A | Quay về inventory; danh sách sản phẩm hiển thị | M |
| TC-CART-001 | Cart | Ở inventory | Thêm một sản phẩm; mở cart | 1 sản phẩm | Badge bằng 1; cart có đúng 1 dòng sản phẩm | H |
| TC-CART-002 | Cart | Ở inventory | Thêm hai sản phẩm khác nhau; mở cart | 2 sản phẩm | Badge bằng 2; cart có đúng 2 dòng | H |
| TC-CART-003 | Cart | Cart có 2 sản phẩm | Xóa sản phẩm thứ nhất | Tên sản phẩm thứ nhất | Cart còn 1 sản phẩm; sản phẩm thứ hai vẫn tồn tại | H |
| TC-CART-004 | Cart | Cart có ít nhất 1 sản phẩm | Xóa toàn bộ sản phẩm | N/A | Cart rỗng; không còn dòng sản phẩm và badge biến mất | M |
| TC-CHECK-001 | Checkout | Cart có 1 sản phẩm | Nhấn Checkout | N/A | Mở trang Your Information | H |
| TC-CHECK-002 | Checkout | Ở Your Information | Nhập đủ first name, last name, postal code; Continue | Test / Student / 12345 | Mở Checkout: Overview | H |
| TC-CHECK-003 | Checkout | Ở Your Information | Bỏ trống dữ liệu bắt buộc; Continue | Empty | Hiện thông báo lỗi trường bắt buộc | M |
| TC-CHECK-004 | Checkout | Ở Overview | Kiểm tra item, subtotal, tax, total | 1 sản phẩm | Thông tin đơn hàng hiển thị; total bằng subtotal + tax | H |
| TC-CHECK-005 | Checkout | Ở Overview | Nhấn Finish | N/A | Hiện thông báo Thank you for your order! | H |

## Ghi chú thực thi
- Mỗi test cần ghi Actual Result, Status (Pass/Fail/Blocked/N/A), ngày chạy và bằng chứng ảnh nếu có.
- Không đánh dấu Pass chỉ dựa trên kết quả mong đợi; phải chạy trên website.
- Các test đăng ký là N/A do chức năng không hiện diện trong phạm vi ứng dụng SauceDemo.
