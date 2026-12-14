#!/usr/bin/env python3
"""Small, dependency-free retrieval step for the SauceDemo assignment.

This script retrieves relevant local corpus files and builds a grounded prompt.
It does not call an LLM; paste the generated prompt into the GenAI tool you use.
"""
from __future__ import annotations

import argparse
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CORPUS = ROOT / "docs" / "ai-rag"
OUTPUT = CORPUS / "retrieved-prompt.md"
STOP_WORDS = {
    "the", "and", "for", "with", "from", "that", "this", "what", "when",
    "where", "which", "into", "cua", "cac", "cho", "cua", "la", "va",
    "tren", "trong", "mot", "nhung", "duoc", "phai", "kiem", "thu",
}


def tokens(text: str) -> set[str]:
    return {
        token.lower()
        for token in re.findall(r"[A-Za-zÀ-ỹ0-9_-]+", text)
        if len(token) > 1 and token.lower() not in STOP_WORDS
    }


def retrieve(query: str, top_k: int) -> list[tuple[int, Path, str]]:
    query_terms = tokens(query)
    ranked: list[tuple[int, Path, str]] = []
    for path in sorted(CORPUS.glob("*-corpus.md")):
        content = path.read_text(encoding="utf-8")
        document_terms = tokens(content)
        score = len(query_terms & document_terms)
        if score:
            ranked.append((score, path, content))
    ranked.sort(key=lambda item: (-item[0], item[1].name))
    return ranked[:top_k]


def main() -> None:
    parser = argparse.ArgumentParser(description="Retrieve SauceDemo RAG context and build a GenAI prompt.")
    parser.add_argument("query", help="Câu hỏi hoặc chủ đề cần sinh Test Plan/Test Case")
    parser.add_argument("--top-k", type=int, default=2, help="Số tài liệu context tối đa (mặc định 2)")
    args = parser.parse_args()

    results = retrieve(args.query, max(1, args.top_k))
    if not results:
        raise SystemExit("Không tìm thấy tài liệu phù hợp. Hãy thử query có từ khóa cụ thể hơn.")

    sections = [
        "# Prompt được tạo từ RAG",
        "",
        "Bạn là chuyên gia kiểm thử phần mềm. Hãy trả lời dựa trên context được truy xuất bên dưới.",
        "Không tự tạo chức năng không có trong ứng dụng. Nếu nguồn không hỗ trợ kết luận, hãy ghi rõ cần xác minh.",
        "",
        f"## Câu hỏi: {args.query}",
        "",
        "## Context đã truy xuất",
    ]
    for score, path, content in results:
        sections.extend([f"### {path.name} (relevance score: {score})", "", content, ""])
    sections.extend([
        "## Yêu cầu đầu ra",
        "Nếu tạo Test Plan: nêu mục tiêu, phạm vi, môi trường, dữ liệu, phương pháp, tiêu chí bắt đầu/kết thúc và rủi ro.",
        "Nếu tạo Test Case: cung cấp ID, module, tiền điều kiện, bước, dữ liệu, expected result và priority.",
        "Phân biệt rõ nội dung từ nguồn với giả định cần xác minh. Không ghi kết quả chạy test nếu chưa thực thi.",
        "",
    ])
    OUTPUT.write_text("\n".join(sections), encoding="utf-8")
    print(f"Đã truy xuất {len(results)} tài liệu:")
    for score, path, _ in results:
        print(f"  - {path.name} (score={score})")
    print(f"Prompt đã lưu tại: {OUTPUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
