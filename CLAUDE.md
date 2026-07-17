# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Trạng thái kho lưu trữ

Đây là kho lưu trữ học tập cá nhân để nghiên cứu thuật toán và cấu trúc dữ liệu. Hiện tại kho gần như trống:

- [roadmap.md](roadmap.md) — nhúng [image.png](image.png), một đồ thị phụ thuộc các chủ đề cần học theo phong cách NeetCode.
- Chưa có mã nguồn, hệ thống build, framework kiểm thử hay tệp khai báo phụ thuộc nào.

Chưa có git repository nào được khởi tạo ở đây. Cũng chưa có lệnh build, lint hay test vì chưa có mã nguồn — đừng tự bịa ra chúng.

## Lộ trình học

Thứ tự học dự kiến, lấy từ [image.png](image.png), tuân theo quan hệ phụ thuộc giữa các chủ đề:

1. Arrays & Hashing (gốc)
2. Two Pointers, Stack
3. Binary Search, Sliding Window, Linked List
4. Trees
5. Tries, Backtracking
6. Heap / Priority Queue, Graphs, 1-D DP
7. Intervals, Greedy, Advanced Graphs, 2-D DP, Bit Manipulation
8. Math & Geometry

Khi thêm lời giải hoặc ghi chú, hãy tổ chức chúng theo tên các chủ đề này để kho luôn khớp với lộ trình.

## Làm việc trong kho này

Vì chưa có quy ước nào được thiết lập, khi tạo mã nguồn đầu tiên:

- Hỏi người dùng đang học bằng ngôn ngữ nào trước khi dựng khung, thay vì tự giả định.
- Giữ mỗi lời giải độc lập và có thể chạy riêng để có thể kiểm thử tách biệt.
- Sau khi đã chọn ngôn ngữ và cấu trúc, cập nhật tệp này với các lệnh build/run/test thực tế.
