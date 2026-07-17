---

excalidraw-plugin: parsed
tags: [excalidraw]

---
==⚠  Switch to EXCALIDRAW VIEW in the MORE OPTIONS menu of this document. ⚠== You can decompress Drawing data with the command palette: 'Decompress current Excalidraw file'. For more info check in plugin settings under 'Saving'


# Excalidraw Data

## Text Elements

Dùng mảng
Nếu độ dài của s và t khác nhau → trả về false.
Tạo một mảng count gồm 26 phần tử (ứng với a đến z).
Duyệt chuỗi s, mỗi ký tự tăng số đếm lên 1.
Duyệt chuỗi t, mỗi ký tự giảm số đếm đi 1.
Nếu trong quá trình giảm có phần tử nào nhỏ hơn 0 → trả về false.
Duyệt xong mà không có vấn đề → trả về true.

Phát thảo cách giải
Ví dụ:

s = "anagram"
t = "nagaram"

Bước 1: Kiểm tra độ dài

Nếu độ dài khác nhau thì chắc chắn không phải anagram.


"abc"
"ab"
=> false


Bước 2: Tạo mảng đếm 26 phần tử


count = [0,0,0,...,0]


Mỗi vị trí tương ứng với một chữ cái:

0 -> a
1 -> b
2 -> c
...
25 -> z


Bước 3: Duyệt chuỗi `s`

Mỗi ký tự tăng lên 1.

a -> +1
n -> +1
a -> +1
g -> +1
r -> +1
a -> +1
m -> +1


Kết quả:

a = 3
g = 1
m = 1
n = 1
r = 1


---
Bước 4: Duyệt chuỗi `t`

Mỗi ký tự giảm đi 1.

n -> -1
a -> -1
g -> -1
a -> -1
r -> -1
a -> -1
m -> -1

a = 0
g = 0
m = 0
n = 0
r = 0

Mọi ký tự đều trở về **0** ⇒ Hai chuỗi là **anagram**.

---

### Nếu không phải anagram

s = "rat"
t = "car"


Sau khi đếm `s`:

```text
a = 1
r = 1
t = 1
```

Duyệt `t`:


c -> giảm

c = 0 -> -1


Có giá trị **< 0** ⇒ `t` có ký tự mà `s` không có ⇒ trả về **false**.

---

### Độ phức tạp

* **Time:** `O(n)`
* **Space:** `O(1)` (chỉ dùng mảng 26 phần tử).

 ^SUFhuiKl

Đề bài Kiểm tra 2 chuổi có map với nhau ko ko phân biệt thứ tư
ví dụ:
abc và cba =>true
abbc và abcd =>false
abbc và bbca => true ^peKNI5U4

## Bước 2:  ^b4gKvWrM

%%
## Drawing
```compressed-json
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
```
%%