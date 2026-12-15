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


# HƯỚNG DẪN CHẠY BÀI TỪ ĐẦU (WINDOWS)

Phần này dành cho máy chưa cài môi trường. Làm theo thứ tự, không chạy lệnh trước khi cài .NET SDK.

## A. Cài các phần mềm cần thiết

1. **.NET 8 SDK:** tải tại https://dotnet.microsoft.com/download/dotnet/8.0 và cài bản SDK dành cho Windows x64. Lưu ý phải cài SDK, không chỉ cài .NET Runtime.
2. **Visual Studio Code:** tải tại https://code.visualstudio.com/.
3. **Google Chrome:** cài và cập nhật Chrome bản mới.
4. Mở VS Code → Extensions (Ctrl + Shift + X) → tìm và cài **C# Dev Kit** của Microsoft.
5. Sau khi cài xong, đóng rồi mở lại VS Code.

## B. Tải source code về máy

Mở PowerShell hoặc Terminal trên Windows. Chọn thư mục muốn lưu bài, sau đó chạy:

    git clone https://github.com/0388580298co-dot/asm_onl.git
    cd asm_onl
    code .

Nếu máy chưa có lệnh git, có thể tải source bằng nút **Code → Download ZIP** trên GitHub, giải nén, mở thư mục asm_onl bằng VS Code.

## C. Kiểm tra cài đặt

Mở Terminal trong VS Code bằng menu **Terminal → New Terminal**, chạy:

    dotnet --version

Kết quả cần là phiên bản 8.x hoặc mới hơn. Nếu báo dotnet is not recognized, cài .NET 8 SDK, kiểm tra lại và mở terminal mới.

## D. Khôi phục thư viện và chạy toàn bộ bài kiểm thử

Đảm bảo Terminal đang ở thư mục gốc asm_onl (thư mục có file SauceDemo.sln), sau đó chạy lần lượt:

    dotnet restore
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

- dotnet restore: tải các thư viện NUnit, Selenium và công cụ kiểm thử cần thiết.
- dotnet test: biên dịch dự án, mở Chrome ở chế độ nền và chạy các test tự động.
- Lần chạy đầu có thể lâu hơn vì cần tải package và Selenium Manager tự tìm ChromeDriver tương thích.
- Máy cần có Internet để truy cập SauceDemo và tải các thành phần còn thiếu.

Khi hoàn tất, Terminal sẽ hiển thị số lượng Passed, Failed và Skipped. Chỉ ghi kết quả thực tế sau khi lệnh chạy xong.

## E. Chạy và quan sát trình duyệt Chrome

Mặc định test chạy ở chế độ headless (Chrome không hiện cửa sổ). Nếu muốn nhìn các thao tác tự động:

    $env:HEADLESS="false"
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

Muốn chuyển lại chế độ chạy nền:

    $env:HEADLESS="true"

Các biến môi trường này chỉ áp dụng cho cửa sổ PowerShell hiện tại.

## F. Chạy từng nhóm kiểm thử

Chạy riêng chức năng đăng nhập:

    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter "FullyQualifiedName~LoginTests"

Chạy riêng sản phẩm và sắp xếp:

    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter "FullyQualifiedName~ProductTests"

Chạy riêng giỏ hàng và thanh toán:

    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter "FullyQualifiedName~CartAndCheckoutTests"

## G. Xuất báo cáo kết quả để nộp

Chạy lệnh:

    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --logger "trx;LogFileName=TestResults.trx"

Mở thư mục SauceDemo.Tests\TestResults để tìm file .trx. Có thể xem kết quả từng test trong VS Code Test Explorer hoặc mở file TRX bằng công cụ hỗ trợ đọc TRX. Chụp ảnh màn hình kết quả chạy thành công để đưa vào báo cáo nếu giảng viên yêu cầu.

## H. Tài khoản kiểm thử

| Mục đích | Username | Password |
|---|---|---|
| Đăng nhập thành công | standard_user | secret_sauce |
| Tài khoản bị khóa | locked_out_user | secret_sauce |
| Thông tin sai | wrong_user | wrong_password |
| Bỏ trống | Để trống | Để trống |

Đây là tài khoản demo công khai của website SauceDemo. Không thay bằng tài khoản cá nhân.

## I. Lỗi thường gặp và cách xử lý

| Lỗi | Cách xử lý |
|---|---|
| dotnet không được nhận diện | Cài .NET 8 SDK, đóng/mở lại PowerShell hoặc khởi động lại máy. |
| git không được nhận diện | Cài Git for Windows hoặc tải source bằng Download ZIP. |
| Không tải được NuGet package | Kiểm tra Internet rồi chạy lại dotnet restore. |
| Chrome không mở được | Cập nhật Chrome, đóng các tiến trình Chrome bị treo và thử HEADLESS=true. |
| Không truy cập được website | Mở https://www.saucedemo.com/ bằng Chrome để kiểm tra mạng; nếu website hoặc mạng gián đoạn thì ghi nhận Blocked, không kết luận lỗi ứng dụng. |
| Test timeout hoặc selector không tìm thấy | Kiểm tra website có tải hoàn chỉnh không; nếu giao diện thay đổi, cần kiểm tra lại locator trong thư mục SauceDemo.Tests/Pages. |

## J. Những việc cần hoàn tất trước khi nộp

- Chạy toàn bộ test trên máy của mình.
- Lưu file TRX và ảnh chụp kết quả thực tế.
- Điền họ tên, lớp, ngày thực hiện vào báo cáo theo yêu cầu lớp học.
- Bổ sung minh chứng prompt và output GenAI thực tế mà mình đã sử dụng.
- Không tự ghi PASS cho test chưa chạy. Nhóm Register được ghi N/A vì SauceDemo không có chức năng đăng ký tài khoản công khai.

Mở Terminal & Kiểm tra môi trường:

Nhấn `Ctrl + `` để mở Terminal (PowerShell).

Kiểm tra phiên bản .NET bằng lệnh:

PowerShell
dotnet --version
(Nếu chưa có, cần tải và cài đặt .NET 8 SDK, sau đó khởi động lại VS Code).

Tải thư viện & Biên dịch (Build):

Chạy lần lượt 2 lệnh:

PowerShell
dotnet restore
dotnet build
(Nếu Terminal đang đứng ở thư mục cha ASM, hãy chạy cd .\Cau2\SauceDemo.Tests trước).

Chạy kiểm thử (Run Tests):

Chạy các nhóm test chính (loại trừ lỗi đã biết):

PowerShell
dotnet test --filter "TestCategory!=KnownDefect" --logger "console;verbosity=normal"
Hoặc chạy riêng từng phần bằng cách thay Login bằng Product, Cart, Sort, hoặc Checkout:

PowerShell
dotnet test --filter "TestCategory=Login"
Xuất file báo cáo kết quả:

Chạy lệnh sau để xuất file ketqua.trx lưu trong thư mục SauceDemo.Tests/TestResults/:

PowerShell
dotnet test --filter "TestCategory!=KnownDefect"
