# SauceDemo UI Automation - Advanced Software Testing (C#)

Bộ bài làm theo đề Assignment môn Kiểm thử nâng cao. Dự án gồm Test Plan, bộ test case chi tiết, kiểm thử UI tự động bằng C# + NUnit + Selenium, tài liệu GenAI + RAG, prompt gốc, bản AI sinh và bản đã hiệu chỉnh.

## Lưu ý phạm vi
SauceDemo không cung cấp chức năng đăng ký tài khoản trên giao diện. Nhóm test Register được ghi nhận Not Applicable / Blocked by product scope, kèm kiểm tra xác minh không có luồng đăng ký công khai. Không tự tạo ra chức năng không tồn tại. Checkout được kiểm thử tới bước xác nhận đơn hàng bằng dữ liệu demo.

## Yêu cầu
- Windows 10/11, .NET SDK 8.0+, VS Code, Google Chrome, Internet.

## Chạy nhanh bằng PowerShell
    dotnet restore
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

Selenium Manager tự xử lý ChromeDriver tương thích khi chạy lần đầu. Mặc định Chrome chạy headless. Muốn nhìn trình duyệt:
    $env:HEADLESS="false"
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

## Tài khoản SauceDemo
| Tài khoản | Mật khẩu | Kết quả mong đợi |
|---|---|---|
| standard_user | secret_sauce | Đăng nhập thành công |
| locked_out_user | secret_sauce | Báo user bị khóa |
| wrong_user | wrong_password | Báo thông tin không khớp |
| (trống) | (trống) | Báo Username is required |

Đây là tài khoản demo công khai của SauceDemo, không phải tài khoản cá nhân.

## Cấu trúc
- SauceDemo.Tests/Config: cấu hình URL, credentials, browser.
- SauceDemo.Tests/Drivers: khởi tạo WebDriver.
- SauceDemo.Tests/Pages: Page Object Model.
- SauceDemo.Tests/Tests: login, sản phẩm, giỏ hàng, checkout.
- docs/: Test Plan, test cases, test execution và hồ sơ GenAI + RAG.

## Xuất báo cáo
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --logger "trx;LogFileName=TestResults.trx"

File TRX nằm trong thư mục TestResults của project. Kết quả thực tế phụ thuộc website, mạng và Chrome tại máy chạy; không ghi trước PASS khi chưa thực thi.

## Thiết kế
- Page Object Model, explicit waits và selector data-test.
- Mỗi test tạo/hủy browser riêng để tránh dữ liệu ảnh hưởng lẫn nhau.
- Checkout dùng dữ liệu giả lập: 12345, Test, 12345.

## Tài liệu nộp bài
- [Test Plan](docs/test-plan.md)
- [Bộ Test Case chi tiết](docs/test-cases.md)
- [Hướng dẫn VS Code và chạy bài](docs/vscode-setup.md)
- [Mẫu báo cáo thực thi](docs/test-execution.md)
- [Quy trình GenAI + RAG](docs/ai-rag/03-rag-method.md)
- [Prompt, bản AI sinh và bản đã hiệu chỉnh](docs/ai-rag/04-prompt-log.md)

## Kiểm thử tự động
Hiện có 13 trường hợp tự động hóa bằng NUnit/Selenium, bao gồm đăng nhập, dữ liệu 6 sản phẩm, chi tiết sản phẩm, 4 kiểu sắp xếp, giỏ hàng và checkout. Các trường hợp Register được mô tả trong test case thủ công và đánh dấu N/A do ứng dụng không có chức năng này.

- [Công cụ RAG chạy được và hướng dẫn](tools/README.md)
