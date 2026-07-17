# Insertion Sort Guide

Bài viết này giải thích **Insertion Sort** từ khái niệm, nguyên lý hoạt động, mô phỏng từng bước, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các hàm sắp xếp có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

> Bài trước: [4_Selection_Sort_Guide.md](4_Selection_Sort_Guide.md)

---

## 1. Khái niệm

**Insertion Sort** là thuật toán sắp xếp dựa trên ý tưởng:

> Lấy từng phần tử trong đoạn chưa sắp xếp, rồi chèn nó vào đúng vị trí trong đoạn đã sắp xếp.

Cách hoạt động này giống như khi bạn sắp xếp bài trên tay:

1. Tay trái giữ các lá bài đã được sắp xếp.
2. Lấy một lá bài mới.
3. So sánh từ phải sang trái trong nhóm bài đã sắp xếp.
4. Dịch các lá bài lớn hơn sang phải.
5. Chèn lá bài mới vào đúng vị trí.

Ví dụ:

```text
[5, 1, 4, 2, 8]
```

Bắt đầu xem phần tử đầu tiên `5` là đoạn đã sắp xếp:

```text
[5 | 1, 4, 2, 8]
```

Lấy `1`, chèn vào đúng vị trí trong `[5]`:

```text
[1, 5 | 4, 2, 8]
```

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Kiểu thuật toán | Sắp xếp bằng so sánh |
| Sắp xếp tại chỗ | Có |
| Ổn định | Có |
| Dễ hiểu | Dễ |
| Tốt với mảng nhỏ | Có |
| Tốt với mảng gần sắp xếp | Có |
| Hiệu quả với dữ liệu lớn | Không bằng các thuật toán O(n log n) |

Insertion Sort ổn định nếu trong lúc dịch phần tử, ta chỉ dịch khi `arr[j] > key`, không dịch khi bằng nhau.

---

## 2. Nguyên lý hoạt động

Giả sử có mảng `n` phần tử.

Insertion Sort chia mảng thành 2 phần:

- Bên trái: đoạn đã sắp xếp.
- Bên phải: đoạn chưa sắp xếp.

Ban đầu:

- Phần tử đầu tiên được xem là đã sắp xếp.
- Bắt đầu từ phần tử thứ hai, lần lượt lấy từng phần tử gọi là `key`.
- So sánh `key` với các phần tử bên trái.
- Dịch các phần tử lớn hơn `key` sang phải.
- Chèn `key` vào vị trí trống.

### Pseudocode

```text
insertionSort(arr):
    n = length(arr)

    for i from 1 to n - 1:
        key = arr[i]
        j = i - 1

        while j >= 0 and arr[j] > key:
            arr[j + 1] = arr[j]
            j = j - 1

        arr[j + 1] = key
```

Điểm quan trọng:

- `key` là phần tử đang cần chèn.
- `j` chạy từ phải sang trái trong đoạn đã sắp xếp.
- Các phần tử lớn hơn `key` bị dịch sang phải.
- Khi tìm được vị trí phù hợp, đặt `key` vào đó.

---

## 3. Mô phỏng

Ví dụ sắp xếp tăng dần mảng:

```text
[5, 1, 4, 2, 8]
```

### Sơ đồ luồng

```mermaid
flowchart TD
    A["Bắt đầu"] --> B["Xem arr[0] là đoạn đã sắp xếp"]
    B --> C["Lấy key = arr[i]"]
    C --> D["j = i - 1"]
    D --> E{"j >= 0 và arr[j] > key?"}
    E -- "Có" --> F["Dịch arr[j] sang phải"]
    F --> G["Giảm j"]
    G --> E
    E -- "Không" --> H["Chèn key vào arr[j + 1]"]
    H --> I{"Còn phần tử chưa xử lý?"}
    I -- "Có" --> C
    I -- "Không" --> J["Mảng đã sắp xếp"]
```

### Mô phỏng từng lượt

#### Ban đầu

```text
[5 | 1, 4, 2, 8]
 ^
 đoạn đã sắp xếp
```

#### Lượt 1: `i = 1`, `key = 1`

Đoạn đã sắp xếp: `[5]`

So sánh từ phải sang trái:

| Bước | Hành động | Mảng |
| ---- | --------- | ---- |
| So sánh `5 > 1` | Dịch `5` sang phải | `[5, 5, 4, 2, 8]` |
| Hết phần tử bên trái | Chèn `1` vào vị trí `0` | `[1, 5, 4, 2, 8]` |

Kết quả sau lượt 1:

```text
[1, 5 | 4, 2, 8]
```

#### Lượt 2: `i = 2`, `key = 4`

Đoạn đã sắp xếp: `[1, 5]`

| Bước | Hành động | Mảng |
| ---- | --------- | ---- |
| So sánh `5 > 4` | Dịch `5` sang phải | `[1, 5, 5, 2, 8]` |
| So sánh `1 > 4` | Sai, dừng dịch | `[1, 5, 5, 2, 8]` |
| Chèn `4` sau `1` | Đặt `4` vào vị trí `1` | `[1, 4, 5, 2, 8]` |

Kết quả sau lượt 2:

```text
[1, 4, 5 | 2, 8]
```

#### Lượt 3: `i = 3`, `key = 2`

Đoạn đã sắp xếp: `[1, 4, 5]`

| Bước | Hành động | Mảng |
| ---- | --------- | ---- |
| So sánh `5 > 2` | Dịch `5` sang phải | `[1, 4, 5, 5, 8]` |
| So sánh `4 > 2` | Dịch `4` sang phải | `[1, 4, 4, 5, 8]` |
| So sánh `1 > 2` | Sai, dừng dịch | `[1, 4, 4, 5, 8]` |
| Chèn `2` sau `1` | Đặt `2` vào vị trí `1` | `[1, 2, 4, 5, 8]` |

Kết quả sau lượt 3:

```text
[1, 2, 4, 5 | 8]
```

#### Lượt 4: `i = 4`, `key = 8`

Đoạn đã sắp xếp: `[1, 2, 4, 5]`

| Bước | Hành động | Mảng |
| ---- | --------- | ---- |
| So sánh `5 > 8` | Sai, không dịch | `[1, 2, 4, 5, 8]` |
| Chèn `8` tại chỗ cũ | Không thay đổi | `[1, 2, 4, 5, 8]` |

Kết quả:

```text
[1, 2, 4, 5, 8]
```

### Hình dung nhanh

```text
Ban đầu:       [5 | 1, 4, 2, 8]
Lượt 1:        [1, 5 | 4, 2, 8]
Lượt 2:        [1, 4, 5 | 2, 8]
Lượt 3:        [1, 2, 4, 5 | 8]
Lượt 4:        [1, 2, 4, 5, 8]
```

Dấu `|` chia đoạn đã sắp xếp ở bên trái và đoạn chưa sắp xếp ở bên phải.

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây sắp xếp tăng dần và sửa trực tiếp mảng/list đầu vào.

### 4.1 C#

```csharp
using System;

public class InsertionSortExample
{
    static void InsertionSort(int[] arr)
    {
        int n = arr.Length;

        for (int i = 1; i < n; i++)
        {
            int key = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }

            arr[j + 1] = key;
        }
    }

    public static void Main()
    {
        int[] nums = { 5, 1, 4, 2, 8 };
        InsertionSort(nums);
        Console.WriteLine(string.Join(", ", nums));
    }
}
```

### 4.2 Python

```python
def insertion_sort(arr: list[int]) -> None:
    n = len(arr)

    for i in range(1, n):
        key = arr[i]
        j = i - 1

        while j >= 0 and arr[j] > key:
            arr[j + 1] = arr[j]
            j -= 1

        arr[j + 1] = key


nums = [5, 1, 4, 2, 8]
insertion_sort(nums)
print(nums)
```

### 4.3 TypeScript

```typescript
function insertionSort(arr: number[]): void {
  const n = arr.length;

  for (let i = 1; i < n; i++) {
    const key = arr[i];
    let j = i - 1;

    while (j >= 0 && arr[j] > key) {
      arr[j + 1] = arr[j];
      j--;
    }

    arr[j + 1] = key;
  }
}

const nums = [5, 1, 4, 2, 8];
insertionSort(nums);
console.log(nums);
```

### 4.4 Java

```java
import java.util.Arrays;

public class InsertionSortExample {
    static void insertionSort(int[] arr) {
        int n = arr.length;

        for (int i = 1; i < n; i++) {
            int key = arr[i];
            int j = i - 1;

            while (j >= 0 && arr[j] > key) {
                arr[j + 1] = arr[j];
                j--;
            }

            arr[j + 1] = key;
        }
    }

    public static void main(String[] args) {
        int[] nums = { 5, 1, 4, 2, 8 };
        insertionSort(nums);
        System.out.println(Arrays.toString(nums));
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <vector>
using namespace std;

void insertionSort(vector<int>& arr) {
    int n = static_cast<int>(arr.size());

    for (int i = 1; i < n; i++) {
        int key = arr[i];
        int j = i - 1;

        while (j >= 0 && arr[j] > key) {
            arr[j + 1] = arr[j];
            j--;
        }

        arr[j + 1] = key;
    }
}

int main() {
    vector<int> nums = { 5, 1, 4, 2, 8 };
    insertionSort(nums);

    for (int x : nums) {
        cout << x << " ";
    }

    return 0;
}
```

---

## 5. Hàm sắp xếp có sẵn trong từng ngôn ngữ

Trong thực tế, nếu chỉ cần sắp xếp dữ liệu, bạn nên dùng hàm có sẵn. Insertion Sort phù hợp để học hoặc xử lý mảng nhỏ/gần sắp xếp, còn hàm có sẵn thường được tối ưu hơn.

### C#

```csharp
int[] nums = { 5, 1, 4, 2, 8 };
Array.Sort(nums);

var list = new List<int> { 5, 1, 4, 2, 8 };
list.Sort();
```

Ghi nhớ:

- `Array.Sort(nums)` sắp xếp mảng.
- `list.Sort()` sắp xếp `List<T>`.
- Có thể dùng comparer để sắp xếp object hoặc sắp xếp theo thứ tự riêng.

### Python

```python
nums = [5, 1, 4, 2, 8]

nums.sort()                 # sửa trực tiếp list gốc
sorted_nums = sorted(nums)  # trả về list mới
```

Ghi nhớ:

- `list.sort()` thay đổi list gốc.
- `sorted(iterable)` trả về list mới.
- Có thể dùng `key=` và `reverse=True`.
- Python dùng TimSort, rất tốt với dữ liệu đã gần sắp xếp.

### TypeScript

```typescript
const nums = [5, 1, 4, 2, 8];

nums.sort((a, b) => a - b); // tăng dần theo số
nums.sort((a, b) => b - a); // giảm dần theo số
```

Ghi nhớ:

- `Array.prototype.sort()` sửa trực tiếp mảng gốc.
- Sort mặc định theo chuỗi.
- Với số, luôn truyền comparator `(a, b) => a - b`.

Ví dụ lỗi phổ biến:

```typescript
const nums = [10, 2, 1];
nums.sort();
console.log(nums); // [1, 10, 2]
```

### Java

```java
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

int[] nums = { 5, 1, 4, 2, 8 };
Arrays.sort(nums);

List<Integer> list = Arrays.asList(5, 1, 4, 2, 8);
Collections.sort(list);

list.sort(Integer::compareTo);
```

Ghi nhớ:

- `Arrays.sort(array)` dùng cho mảng.
- `Collections.sort(list)` dùng cho `List`.
- `list.sort(comparator)` dùng khi cần comparator tùy chỉnh.

### C++

```cpp
#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

vector<int> nums = { 5, 1, 4, 2, 8 };

sort(nums.begin(), nums.end());                  // tăng dần
sort(nums.begin(), nums.end(), greater<int>());  // giảm dần
stable_sort(nums.begin(), nums.end());           // ổn định
```

Ghi nhớ:

- `std::sort` là lựa chọn phổ biến nhất.
- `std::stable_sort` dùng khi cần giữ thứ tự tương đối của phần tử bằng nhau.
- Với C++20 có thể dùng `std::ranges::sort(nums)`.

---

## 6. Khi nào sử dụng Insertion Sort?

Nên dùng Insertion Sort khi:

- Bạn đang học thuật toán sắp xếp cơ bản.
- Mảng nhỏ.
- Dữ liệu đã gần sắp xếp.
- Cần thuật toán ổn định và in-place.
- Bạn muốn chèn dần phần tử mới vào một đoạn đã sắp xếp.
- Bạn cần thuật toán đơn giản, ít overhead.

Không nên dùng Insertion Sort khi:

- Dữ liệu lớn và ngẫu nhiên.
- Cần hiệu năng tốt ổn định trên mọi trường hợp.
- Có thể dùng hàm sort có sẵn của ngôn ngữ.
- Cần đảm bảo `O(n log n)` cho dữ liệu lớn.

Quy tắc thực tế:

> Insertion Sort rất đáng học vì nó thể hiện rõ ý tưởng "duy trì một đoạn đã sắp xếp". Nó cũng là thành phần hữu ích trong một số thuật toán sort thực tế khi xử lý các đoạn nhỏ.

---

## 7. Độ phức tạp

### Thời gian

| Trường hợp | Độ phức tạp | Giải thích |
| ---------- | :---------: | ---------- |
| Tốt nhất | O(n) | Mảng đã sắp xếp, mỗi `key` chỉ cần so sánh một lần |
| Trung bình | O(n²) | Mỗi phần tử có thể phải dịch qua nhiều vị trí |
| Xấu nhất | O(n²) | Mảng ngược thứ tự, mỗi `key` phải đi về gần đầu |

### Bộ nhớ

| Phiên bản | Độ phức tạp bộ nhớ | Giải thích |
| -------- | :----------------: | ---------- |
| Đổi/dịch trực tiếp trên mảng | O(1) | Chỉ cần `key`, `i`, `j` |

### Số lần so sánh và dịch phần tử

Trường hợp tốt nhất, ví dụ:

```text
[1, 2, 3, 4, 5]
```

Mỗi phần tử chỉ cần kiểm tra một lần, không cần dịch:

```text
O(n)
```

Trường hợp xấu nhất, ví dụ:

```text
[5, 4, 3, 2, 1]
```

Mỗi phần tử mới phải dịch qua toàn bộ đoạn đã sắp xếp:

```text
1 + 2 + 3 + ... + (n - 1) = n * (n - 1) / 2
```

Vì vậy:

```text
O(n²)
```

---

## 8. Vì sao Insertion Sort ổn định?

Insertion Sort ổn định nếu điều kiện dịch phần tử là:

```text
arr[j] > key
```

Khi hai phần tử bằng nhau, ví dụ `arr[j] == key`, thuật toán không dịch phần tử bên trái sang phải. Vì vậy thứ tự tương đối ban đầu được giữ nguyên.

Ví dụ:

```text
[(2, "A"), (1, "X"), (2, "B")]
```

Sau khi sắp xếp theo số:

```text
[(1, "X"), (2, "A"), (2, "B")]
```

`(2, "A")` vẫn đứng trước `(2, "B")`.

Nếu dùng điều kiện:

```text
arr[j] >= key
```

thì phần tử bằng nhau cũng bị dịch, có thể làm mất tính ổn định.

---

## 9. Insertion Sort giảm dần

Nếu muốn sắp xếp giảm dần, thay điều kiện dịch từ:

```text
arr[j] > key
```

thành:

```text
arr[j] < key
```

Pseudocode:

```text
insertionSortDescending(arr):
    n = length(arr)

    for i from 1 to n - 1:
        key = arr[i]
        j = i - 1

        while j >= 0 and arr[j] < key:
            arr[j + 1] = arr[j]
            j = j - 1

        arr[j + 1] = key
```

Ví dụ:

```text
[5, 1, 4, 2, 8]

Lượt 1: chèn 1 -> [5, 1, 4, 2, 8]
Lượt 2: chèn 4 -> [5, 4, 1, 2, 8]
Lượt 3: chèn 2 -> [5, 4, 2, 1, 8]
Lượt 4: chèn 8 -> [8, 5, 4, 2, 1]
```

Kết quả:

```text
[8, 5, 4, 2, 1]
```

---

## 10. Biến thể: Binary Insertion Sort

Trong Insertion Sort thường, ta tìm vị trí chèn bằng cách so sánh từ phải sang trái.

**Binary Insertion Sort** dùng Binary Search để tìm vị trí chèn trong đoạn đã sắp xếp.

Ý tưởng:

1. Với mỗi `key`, đoạn bên trái đã sắp xếp.
2. Dùng Binary Search để tìm vị trí cần chèn.
3. Dịch các phần tử sang phải.
4. Chèn `key`.

Ưu điểm:

- Giảm số lần so sánh từ O(n²) xuống O(n log n).

Nhưng:

- Vẫn phải dịch phần tử.
- Số lần dịch trong trường hợp xấu nhất vẫn là O(n²).
- Tổng độ phức tạp thời gian vẫn là O(n²).

Vì vậy Binary Insertion Sort tốt hơn ở số lần so sánh, nhưng không biến Insertion Sort thành thuật toán O(n log n).

---

## 11. Lỗi thường gặp

### 11.1 Ghi đè mất `key`

Sai:

```text
while j >= 0 and arr[j] > arr[i]:
    arr[j + 1] = arr[j]
```

Khi dịch phần tử, vị trí `i` có thể bị ghi đè, làm mất giá trị ban đầu cần chèn.

Đúng:

```text
key = arr[i]

while j >= 0 and arr[j] > key:
    arr[j + 1] = arr[j]

arr[j + 1] = key
```

### 11.2 Quên giảm `j`

Sai:

```text
while j >= 0 and arr[j] > key:
    arr[j + 1] = arr[j]
```

Vòng lặp sẽ không tiến về bên trái.

Đúng:

```text
while j >= 0 and arr[j] > key:
    arr[j + 1] = arr[j]
    j = j - 1
```

### 11.3 Chèn sai vị trí sau vòng while

Sau khi vòng while kết thúc, `j` đang đứng ở vị trí **trước** nơi cần chèn.

Vì vậy phải gán:

```text
arr[j + 1] = key
```

Không phải:

```text
arr[j] = key
```

### 11.4 Làm mất tính ổn định

Nếu muốn giữ ổn định, dùng:

```text
arr[j] > key
```

Không dùng:

```text
arr[j] >= key
```

### 11.5 Quên comparator khi sort số trong TypeScript

Sai:

```typescript
[10, 2, 1].sort(); // [1, 10, 2]
```

Đúng:

```typescript
[10, 2, 1].sort((a, b) => a - b); // [1, 2, 10]
```

---

## 12. So sánh Insertion Sort với Bubble Sort và Selection Sort

| Tiêu chí | Bubble Sort | Selection Sort | Insertion Sort |
| -------- | ----------- | -------------- | -------------- |
| Ý tưởng | Đẩy phần tử lớn sang phải bằng cặp kề nhau | Chọn phần tử nhỏ nhất còn lại | Chèn phần tử mới vào đoạn đã sắp xếp |
| Tốt nhất | O(n) nếu có `swapped` | O(n²) | O(n) |
| Trung bình | O(n²) | O(n²) | O(n²) |
| Xấu nhất | O(n²) | O(n²) | O(n²) |
| Bộ nhớ | O(1) | O(1) | O(1) |
| Ổn định | Có | Không mặc định | Có |
| Tốt với mảng gần sorted | Có nếu tối ưu | Không | Có |
| Số lần swap/dịch | Có thể nhiều swap | Ít swap | Có thể nhiều dịch |

Nói ngắn gọn:

- Bubble Sort: đổi nhiều cặp kề nhau.
- Selection Sort: chọn min rồi swap một lần.
- Insertion Sort: lấy `key` rồi chèn vào vị trí đúng.

---

## 13. So sánh nhanh với một số thuật toán khác

| Thuật toán | Tốt nhất | Trung bình | Xấu nhất | Bộ nhớ | Ổn định | Ghi chú |
| ---------- | :------: | :--------: | :------: | :----: | :-----: | ------- |
| Bubble Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Dễ học, có thể dừng sớm |
| Selection Sort | O(n²) | O(n²) | O(n²) | O(1) | Không mặc định | Ít swap |
| Insertion Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Tốt với mảng nhỏ/gần sắp xếp |
| Merge Sort | O(n log n) | O(n log n) | O(n log n) | O(n) | Có | Ổn định, cần thêm bộ nhớ |
| Quick Sort | O(n log n) | O(n log n) | O(n²) | O(log n) | Không mặc định | Rất nhanh nếu chọn pivot tốt |
| Heap Sort | O(n log n) | O(n log n) | O(n log n) | O(1) | Không | Đảm bảo xấu nhất tốt |

---

## 14. Bài tập tự luyện

1. Viết Insertion Sort sắp xếp giảm dần.
2. Đếm số lần so sánh và số lần dịch phần tử khi sort `[5, 1, 4, 2, 8]`.
3. Sửa code để trả về mảng mới, không thay đổi mảng gốc.
4. Sắp xếp danh sách object theo thuộc tính `age`.
5. Viết Binary Insertion Sort.
6. So sánh số bước của Insertion Sort trên `[1, 2, 3, 4, 5]` và `[5, 4, 3, 2, 1]`.
7. Giải thích vì sao Insertion Sort tốt với dữ liệu gần sắp xếp.

---

## 15. Tóm tắt

Insertion Sort là thuật toán sắp xếp cơ bản nhưng rất quan trọng:

- Duy trì đoạn đã sắp xếp ở bên trái.
- Lấy từng `key` từ bên phải.
- Dịch các phần tử lớn hơn `key` sang phải.
- Chèn `key` vào vị trí đúng.
- Tốt nhất `O(n)` khi mảng đã sắp xếp.
- Trung bình và xấu nhất `O(n²)`.
- Bộ nhớ phụ `O(1)`.
- Ổn định nếu chỉ dịch khi `arr[j] > key`.

Insertion Sort thường không dùng trực tiếp cho dữ liệu lớn, nhưng rất hữu ích để học và vẫn xuất hiện trong các thuật toán sort thực tế khi xử lý những đoạn nhỏ hoặc gần sắp xếp.
