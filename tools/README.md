# Công cụ RAG nhỏ cho bài SauceDemo

Yêu cầu: Python 3.10+; không cần cài package ngoài.

Từ thư mục gốc repository, chạy:
    python tools/rag_prompt_builder.py "test case login và tài khoản bị khóa"

Hoặc:
    python tools/rag_prompt_builder.py "cart checkout sort product" --top-k 2

Script thực hiện bước Retrieval bằng chấm điểm giao nhau giữa từ khóa truy vấn và nội dung corpus, chọn các tài liệu phù hợp rồi tạo prompt có context. Kết quả được lưu vào docs/ai-rag/retrieved-prompt.md.

Sau đó:
1. Mở retrieved-prompt.md.
2. Sao chép prompt và context vào Claude, ChatGPT hoặc Gemini.
3. Lưu output AI nguyên bản thành một file riêng.
4. Đối chiếu với yêu cầu gốc và website, chỉnh sửa thủ công.
5. Lưu bản cuối và ghi lại công cụ/ngày sử dụng.

Giới hạn: đây là lexical retrieval minh họa, không phải vector database/semantic embedding. LLM generation được thực hiện ở công cụ GenAI bên ngoài, không tự động gửi dữ liệu ra mạng. Điều này giúp người học kiểm soát nguồn và tránh phát sinh API key/chi phí.
