# TEST PLAN - SauceDemo

## 1. Thông tin chung
- **Dự án:** SauceDemo UI Testing
- **Môn:** Kiểm thử nâng cao (C#)
- **Đối tượng:** https://www.saucedemo.com/
- **Công cụ:** VS Code, .NET 8, NUnit 4, Selenium WebDriver 4, Google Chrome.
- **Chiến lược:** kiểm thử hộp đen kết hợp tự động hóa UI theo Page Object Model.

## 2. Mục tiêu
Xác minh các luồng đăng nhập, danh sách sản phẩm, chi tiết sản phẩm, giỏ hàng và thanh toán hoạt động đúng theo yêu cầu đề bài; kiểm tra dữ liệu hiển thị, thao tác điều hướng, thêm/xóa sản phẩm và bốn kiểu sắp xếp.

## 3. Phạm vi kiểm thử
| Module | Nội dung |
|---|---|
| Register | Xác minh phạm vi: website demo không có màn hình/luồng đăng ký tài khoản công khai. Ghi nhận N/A, không giả định tính năng tồn tại. |
| Login | standard_user, locked_out_user, sai thông tin, bỏ trống thông tin. |
| Product List | Có đúng 6 sản phẩm; tên, giá, mô tả; sắp xếp tên và giá theo hai chiều. |
| Product Detail | Mở chi tiết, đối chiếu tên/giá/mô tả, quay lại danh sách. |
| Cart | Thêm một/nhiều sản phẩm; số lượng; xóa sản phẩm; kiểm tra còn lại. |
| Checkout | Nhập thông tin giao hàng demo, xem tổng quan và hoàn tất đơn hàng. |

## 4. Ngoài phạm vi
- Tạo tài khoản mới, xác thực email, quên mật khẩu: không có luồng tương ứng trong ứng dụng demo.
- Cổng thanh toán thật, giao dịch tiền thật, tích hợp vận chuyển.
- Kiểm thử tải, bảo mật chuyên sâu, API nội bộ và khả năng tương thích mọi trình duyệt.

## 5. Môi trường
- Windows 10/11, .NET SDK 8.0 trở lên.
- VS Code và extension C# Dev Kit.
- Google Chrome có thể khởi chạy; internet cho website và Selenium Manager.
- URL mặc định: https://www.saucedemo.com/

## 6. Dữ liệu kiểm thử
| Nhóm | Username | Password | Mong đợi |
|---|---|---|---|
| Hợp lệ | standard_user | secret_sauce | Vào inventory |
| Bị khóa | locked_out_user | secret_sauce | Hiện thông báo locked out |
| Sai | wrong_user | wrong_password | Hiện thông báo không khớp |
| Trống | (empty) | (empty) | Báo Username is required |

Dữ liệu checkout giả lập: First name = Test; Last name = Student; Postal code = 12345.

## 7. Phương pháp và kỹ thuật
- Phân vùng tương đương: thông tin đăng nhập hợp lệ, sai, bị khóa, để trống.
- Kiểm thử giá trị biên: giỏ hàng 0, 1, 2 sản phẩm; danh sách đúng 6 sản phẩm.
- Kiểm thử dựa trên use case: login → inventory → detail/cart → checkout.
- Kiểm thử giao diện tự động bằng Selenium; NUnit quản lý test và assertion.
- Page Object Model tách locator/thao tác khỏi kịch bản test; explicit wait hạn chế lỗi đồng bộ.

## 8. Tiêu chí bắt đầu
- Máy có .NET 8 SDK và Chrome.
- Có kết nối Internet tới SauceDemo.
- Restore package thành công.

## 9. Tiêu chí kết thúc
- Tất cả test trong phạm vi đã chạy và có kết quả TRX.
- Mọi lỗi được ghi nhận với bước tái hiện, kết quả thực tế/mong đợi.
- Các trường hợp N/A có lý do rõ ràng.

## 10. Rủi ro
| Rủi ro | Ảnh hưởng | Giảm thiểu |
|---|---|---|
| Mất Internet/website không truy cập | Test không chạy | Kiểm tra URL trước khi chạy, ghi Blocked nếu sự cố ngoài hệ thống |
| Chrome/driver không tương thích | Không khởi tạo browser | Dùng Selenium Manager, cập nhật Chrome và .NET |
| Thay đổi giao diện/locator | Test fail | Ưu tiên selector data-test, cập nhật Page Object |
| Dữ liệu demo thay đổi | Assertion sai | Đối chiếu lại dữ liệu thực tế trước khi sửa expected |

## 11. Deliverables
Test Plan, Test Case, source NUnit/Selenium, prompt log, corpus RAG, bản AI sinh, bản hiệu chỉnh, báo cáo TRX sau khi chạy.
