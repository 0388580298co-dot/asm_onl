# HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY TRÊN VS CODE

## 1. Cài phần mềm
1. Cài .NET SDK 8.0 từ trang chính thức Microsoft.
2. Cài Visual Studio Code.
3. Cài Google Chrome.
4. Mở VS Code → Extensions → cài **C# Dev Kit** (Microsoft).
5. Khởi động lại VS Code sau khi cài extension.

## 2. Tải dự án
Mở PowerShell tại thư mục muốn lưu dự án:
    git clone https://github.com/0388580298co-dot/asm_onl.git
    cd asm_onl

Mở thư mục trong VS Code:
    code .

## 3. Kiểm tra môi trường
    dotnet --version
    git --version

Lệnh dotnet phải trả về phiên bản 8.x hoặc cao hơn. Nếu PowerShell báo không nhận diện dotnet, cài .NET SDK và mở cửa sổ PowerShell mới.

## 4. Restore và chạy test
Tại terminal VS Code (Terminal → New Terminal):
    dotnet restore
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

Lần chạy đầu có thể mất thêm thời gian do tải NuGet và Selenium Manager tìm ChromeDriver.

## 5. Hiển thị cửa sổ Chrome
Mặc định chạy headless để CI/terminal ổn định. Muốn quan sát trình duyệt:
    $env:HEADLESS="false"
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj

Đưa về headless:
    $env:HEADLESS="true"

## 6. Chạy riêng một nhóm test
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter FullyQualifiedName~LoginTests
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter FullyQualifiedName~ProductTests
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --filter FullyQualifiedName~CartAndCheckoutTests

## 7. Xuất file kết quả
    dotnet test .\SauceDemo.Tests\SauceDemo.Tests.csproj --logger "trx;LogFileName=TestResults.trx"

Mở Test Explorer trong VS Code để xem từng test. File TRX nằm trong thư mục TestResults của project.

## 8. Lỗi thường gặp
- **dotnet is not recognized:** cài .NET 8 SDK, kiểm tra PATH, đóng/mở lại terminal.
- **Chrome không khởi chạy:** cập nhật Chrome; tắt tiến trình Chrome bị treo; thử HEADLESS=true.
- **Không truy cập được SauceDemo:** kiểm tra Internet/proxy; không đánh dấu FAIL cho lỗi mạng ngoài ứng dụng, ghi Blocked.
- **NuGet restore lỗi:** chạy dotnet restore lại khi mạng ổn định.
- **Test timeout:** mở website thủ công để xác minh website còn hoạt động; không tăng timeout vô hạn để che lỗi.

## 9. Tài khoản và an toàn
Dùng tài khoản demo được liệt kê trong README. Không nhập mật khẩu cá nhân, thẻ ngân hàng hoặc dữ liệu thật.
