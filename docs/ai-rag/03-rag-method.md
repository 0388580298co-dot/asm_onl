# Quy trình GenAI + RAG

## Mục tiêu
Sinh Test Plan và Test Case bám sát yêu cầu bài tập, giảm việc AI tự thêm chức năng không tồn tại.

## Corpus
- SRC-ASSIGNMENT-01: yêu cầu gốc của giảng viên.
- SRC-APP-02: các trang, luồng và giới hạn của ứng dụng mục tiêu.

## Quy trình retrieval-augmented generation
1. Chia tài liệu nguồn thành các đoạn theo chủ đề: phạm vi, login, product, cart, checkout, giới hạn.
2. Gắn metadata ID nguồn để truy xuất và kiểm tra nguồn.
3. Với câu hỏi về phạm vi, truy xuất SRC-ASSIGNMENT-01 và SRC-APP-02.
4. Đưa các đoạn liên quan vào prompt làm context.
5. Yêu cầu GenAI sinh Test Plan và test case theo cấu trúc chuẩn.
6. Đối chiếu từng test case với yêu cầu và khả năng thực tế của website.
7. Chỉnh sửa thủ công: thêm tiền điều kiện, dữ liệu, bước, expected result, priority; đánh dấu Register là N/A nếu UI không hỗ trợ.
8. Lưu prompt, output ban đầu và bản cuối để có thể truy vết.

## Ví dụ truy xuất
- Query: "Các chức năng phải kiểm thử là gì?"
  - Retrieved: SRC-ASSIGNMENT-01.
- Query: "Có thể viết test đăng ký tài khoản trên SauceDemo không?"
  - Retrieved: SRC-ASSIGNMENT-01 và SRC-APP-02.
  - Quyết định: ghi nhận giới hạn ứng dụng, không bịa luồng Register.

## Hạn chế
Đã bổ sung script tools/rag_prompt_builder.py để thực hiện Retrieval thực tế trên corpus cục bộ bằng lexical keyword scoring và tạo prompt có context. Người học đưa prompt đó vào Claude/ChatGPT/Gemini để thực hiện Generation, sau đó lưu output và chỉnh sửa. Pipeline hiện không dùng vector database hoặc embedding service; đây là lexical retrieval nhẹ, không được mô tả sai thành vector search. Xem tools/README.md để chạy.
