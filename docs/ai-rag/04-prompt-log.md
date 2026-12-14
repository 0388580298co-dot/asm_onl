# Prompt Log

## Prompt gốc đã dùng
Bạn là chuyên gia kiểm thử phần mềm. Dựa CHỈ trên phần context được truy xuất từ tài liệu yêu cầu và mô tả ứng dụng, hãy:
1. Tạo Test Plan ngắn gọn.
2. Tạo test case chi tiết cho Register, Product List, Product Detail, Cart, Checkout.
3. Bao gồm ID, tiền điều kiện, bước thực hiện, dữ liệu kiểm thử, kết quả mong đợi, priority.
4. Đảm bảo tất cả yêu cầu kiểm thử login, 6 sản phẩm, chi tiết, cart, xóa sản phẩm, 4 kiểu sort và checkout được bao phủ.
5. Không tự tạo chức năng không có trong ứng dụng. Nếu đề yêu cầu chức năng không tồn tại, ghi rõ N/A và giải thích.
6. Nêu rõ test nào tự động hóa được bằng NUnit/Selenium.
Context RAG:
[Chèn SRC-ASSIGNMENT-01]
[Chèn SRC-APP-02]

## Phiên bản AI sinh
AI đã đề xuất các nhóm test: Login, Product List, Product Detail, Cart và Checkout; tạo các trường hợp dương/âm; đưa ra kiểm tra sort và số lượng cart. Output ban đầu chưa đủ chặt về tiền điều kiện, expected result và ranh giới chức năng Register. Một số bước cần đối chiếu lại với giao diện thật.

## Phiên bản đã chỉnh sửa
- Bổ sung ID theo module (TC-LOG, TC-PL, TC-PD, TC-CART, TC-CHECK, TC-REG).
- Bổ sung dữ liệu đầu vào cụ thể và expected result có thể quan sát/đo lường.
- Tách test chức năng với test kiểm tra giới hạn phạm vi.
- Đánh dấu Register là N/A vì SauceDemo không có luồng đăng ký công khai.
- Thêm kiểm tra subtotal + tax = total ở Checkout Overview.
- Thêm ghi chú Not Run, không giả lập kết quả thực thi.
- Đồng bộ các trường hợp Q2 với test automation NUnit/Selenium.

## Ghi chú học thuật
Phần "AI sinh" ở trên là bản tóm tắt output ban đầu được lưu lại để thể hiện quá trình chỉnh sửa. Khi nộp, người học nên thay bằng ảnh chụp hoặc bản export thực tế từ công cụ GenAI đã sử dụng (Claude/ChatGPT/Gemini), giữ lại prompt và ngày tạo để minh chứng trung thực.
