# Selection Sort Guide

Bài viết này giải thích **Selection Sort** từ khái niệm, nguyên lý hoạt động, mô phỏng từng bước, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các hàm sắp xếp có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

> Bài trước: [3_Bubble_Sort_Guide.md](3_Bubble_Sort_Guide.md)

---

## 1. Khái niệm

**Selection Sort** là thuật toán sắp xếp đơn giản dựa trên ý tưởng:

> Mỗi lượt chọn phần tử nhỏ nhất trong đoạn chưa sắp xếp, rồi đưa nó về đúng vị trí ở đầu đoạn đó.

Nếu sắp xếp tăng dần:

- Chia mảng thành 2 phần:
  - Phần đã sắp xếp ở bên trái.
  - Phần chưa sắp xếp ở bên phải.
- Ở mỗi lượt, tìm phần tử nhỏ nhất trong phần chưa sắp xếp.
- Đổi phần tử nhỏ nhất đó với phần tử đầu tiên của phần chưa sắp xếp.
- Sau mỗi lượt, phần đã sắp xếp tăng thêm 1 phần tử.

Ví dụ:

```text
[5, 1, 4, 2, 8]
```

Lượt đầu tiên:

- Tìm số nhỏ nhất trong toàn bộ mảng: `1`.
- Đổi `1` với phần tử đầu tiên `5`.

```text
[1, 5, 4, 2, 8]
 ^
 đã đúng vị trí
```

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Kiểu thuật toán | Sắp xếp bằng so sánh |
| Sắp xếp tại chỗ | Có, với phiên bản đổi chỗ trực tiếp |
| Ổn định | Không mặc định |
| Dễ hiểu | Rất dễ |
| Số lần swap | Ít hơn Bubble Sort |
| Hiệu quả với dữ liệu lớn | Không |
| Dùng trong thực tế | Hiếm, chủ yếu để học |

Selection Sort không mặc định ổn định vì thao tác đổi chỗ có thể làm thay đổi thứ tự tương đối của các phần tử bằng nhau.

---

## 2. Nguyên lý hoạt động

Giả sử có mảng `n` phần tử.

Ở lượt `i`:

1. Xem vị trí `i` là đầu của đoạn chưa sắp xếp.
2. Tìm vị trí `minIndex` chứa phần tử nhỏ nhất trong đoạn từ `i` đến `n - 1`.
3. Đổi `arr[i]` với `arr[minIndex]`.
4. Sau bước này, `arr[i]` đã nằm đúng vị trí cuối cùng.

Lặp lại từ `i = 0` đến `i = n - 2`.

### Pseudocode

```text
selectionSort(arr):
    n = length(arr)

    for i from 0 to n - 2:
        minIndex = i

        for j from i + 1 to n - 1:
            if arr[j] < arr[minIndex]:
                minIndex = j

        if minIndex != i:
            swap arr[i] and arr[minIndex]
```

Điểm quan trọng:

- Vòng ngoài chọn vị trí cần điền giá trị đúng.
- Vòng trong tìm phần tử nhỏ nhất còn lại.
- Sau mỗi lượt, một phần tử được cố định ở đúng vị trí.

---

## 3. Mô phỏng

Ví dụ sắp xếp tăng dần mảng:

```text
[5, 1, 4, 2, 8]
```

### Sơ đồ luồng

```mermaid
flowchart TD
    A["Bắt đầu"] --> B["Đặt i là đầu đoạn chưa sắp xếp"]
    B --> C["minIndex = i"]
    C --> D["Duyệt j từ i + 1 đến cuối mảng"]
    D --> E{"arr[j] < arr[minIndex]?"}
    E -- "Có" --> F["Cập nhật minIndex = j"]
    E -- "Không" --> G["Giữ minIndex hiện tại"]
    F --> H["Tăng j"]
    G --> H
    H --> I{"Còn phần tử trong đoạn chưa sắp xếp?"}
    I -- "Có" --> E
    I -- "Không" --> J{"minIndex != i?"}
    J -- "Có" --> K["Đổi arr[i] với arr[minIndex]"]
    J -- "Không" --> L["Không cần đổi"]
    K --> M["Vị trí i đã đúng"]
    L --> M
    M --> N{"i đã đến gần cuối mảng?"}
    N -- "Chưa" --> B
    N -- "Rồi" --> O["Mảng đã sắp xếp"]
```

### Mô phỏng từng lượt

#### Lượt 1: `i = 0`

Đoạn chưa sắp xếp:

```text
[5, 1, 4, 2, 8]
 ^
 i
```

Tìm phần tử nhỏ nhất từ vị trí `0` đến `4`.

| So sánh | Min hiện tại | Kết quả |
| ------- | ------------ | ------- |
| `1 < 5` | `1` | Cập nhật `minIndex = 1` |
| `4 < 1` | `1` | Không đổi |
| `2 < 1` | `1` | Không đổi |
| `8 < 1` | `1` | Không đổi |

Đổi `arr[0]` và `arr[1]`:

```text
[1, 5, 4, 2, 8]
 ^
 đã đúng vị trí
```

#### Lượt 2: `i = 1`

Đoạn chưa sắp xếp:

```text
[1, 5, 4, 2, 8]
    ^
    i
```

Tìm phần tử nhỏ nhất từ vị trí `1` đến `4`.

| So sánh | Min hiện tại | Kết quả |
| ------- | ------------ | ------- |
| `4 < 5` | `4` | Cập nhật `minIndex = 2` |
| `2 < 4` | `2` | Cập nhật `minIndex = 3` |
| `8 < 2` | `2` | Không đổi |

Đổi `arr[1]` và `arr[3]`:

```text
[1, 2, 4, 5, 8]
 ^  ^
 đã đúng
```

#### Lượt 3: `i = 2`

Đoạn chưa sắp xếp:

```text
[1, 2, 4, 5, 8]
       ^
       i
```

Tìm phần tử nhỏ nhất từ vị trí `2` đến `4`.

| So sánh | Min hiện tại | Kết quả |
| ------- | ------------ | ------- |
| `5 < 4` | `4` | Không đổi |
| `8 < 4` | `4` | Không đổi |

`minIndex` vẫn là `2`, không cần đổi.

```text
[1, 2, 4, 5, 8]
 ^  ^  ^
 đã đúng
```

#### Lượt 4: `i = 3`

Đoạn chưa sắp xếp:

```text
[1, 2, 4, 5, 8]
          ^
          i
```

Tìm phần tử nhỏ nhất từ vị trí `3` đến `4`.

| So sánh | Min hiện tại | Kết quả |
| ------- | ------------ | ------- |
| `8 < 5` | `5` | Không đổi |

Không cần đổi.

Kết quả:

```text
[1, 2, 4, 5, 8]
```

### Hình dung nhanh

```text
Ban đầu:       [5, 1, 4, 2, 8]
Lượt 1:        [1 | 5, 4, 2, 8]
Lượt 2:        [1, 2 | 4, 5, 8]
Lượt 3:        [1, 2, 4 | 5, 8]
Lượt 4:        [1, 2, 4, 5 | 8]
Hoàn tất:      [1, 2, 4, 5, 8]
```

Dấu `|` chia phần đã sắp xếp ở bên trái và phần chưa sắp xếp ở bên phải.

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây sắp xếp tăng dần và đổi trực tiếp trên mảng/list.

### 4.1 C#

```csharp
using System;

public class SelectionSortExample
{
    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    }

    public static void Main()
    {
        int[] nums = { 5, 1, 4, 2, 8 };
        SelectionSort(nums);
        Console.WriteLine(string.Join(", ", nums));
    }
}
```

### 4.2 Python

```python
def selection_sort(arr: list[int]) -> None:
    n = len(arr)

    for i in range(n - 1):
        min_index = i

        for j in range(i + 1, n):
            if arr[j] < arr[min_index]:
                min_index = j

        if min_index != i:
            arr[i], arr[min_index] = arr[min_index], arr[i]


nums = [5, 1, 4, 2, 8]
selection_sort(nums)
print(nums)
```

### 4.3 TypeScript

```typescript
function selectionSort(arr: number[]): void {
  const n = arr.length;

  for (let i = 0; i < n - 1; i++) {
    let minIndex = i;

    for (let j = i + 1; j < n; j++) {
      if (arr[j] < arr[minIndex]) {
        minIndex = j;
      }
    }

    if (minIndex !== i) {
      const temp = arr[i];
      arr[i] = arr[minIndex];
      arr[minIndex] = temp;
    }
  }
}

const nums = [5, 1, 4, 2, 8];
selectionSort(nums);
console.log(nums);
```

### 4.4 Java

```java
import java.util.Arrays;

public class SelectionSortExample {
    static void selectionSort(int[] arr) {
        int n = arr.length;

        for (int i = 0; i < n - 1; i++) {
            int minIndex = i;

            for (int j = i + 1; j < n; j++) {
                if (arr[j] < arr[minIndex]) {
                    minIndex = j;
                }
            }

            if (minIndex != i) {
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    }

    public static void main(String[] args) {
        int[] nums = { 5, 1, 4, 2, 8 };
        selectionSort(nums);
        System.out.println(Arrays.toString(nums));
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <vector>
using namespace std;

void selectionSort(vector<int>& arr) {
    int n = static_cast<int>(arr.size());

    for (int i = 0; i < n - 1; i++) {
        int minIndex = i;

        for (int j = i + 1; j < n; j++) {
            if (arr[j] < arr[minIndex]) {
                minIndex = j;
            }
        }

        if (minIndex != i) {
            int temp = arr[i];
            arr[i] = arr[minIndex];
            arr[minIndex] = temp;
        }
    }
}

int main() {
    vector<int> nums = { 5, 1, 4, 2, 8 };
    selectionSort(nums);

    for (int x : nums) {
        cout << x << " ";
    }

    return 0;
}
```

---

## 5. Hàm sắp xếp có sẵn trong từng ngôn ngữ

Trong thực tế, nếu mục tiêu là sắp xếp dữ liệu, bạn nên dùng hàm có sẵn thay vì tự viết Selection Sort. Các hàm có sẵn thường dùng thuật toán tối ưu hơn nhiều.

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
- Có thể truyền comparer để sắp xếp theo quy tắc riêng.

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

### TypeScript

```typescript
const nums = [5, 1, 4, 2, 8];

nums.sort((a, b) => a - b); // tăng dần theo số
nums.sort((a, b) => b - a); // giảm dần theo số
```

Ghi nhớ:

- `Array.prototype.sort()` sửa trực tiếp mảng gốc.
- Sort mặc định theo chuỗi, không phải theo số.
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

list.sort((a, b) -> a - b);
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

## 6. Khi nào sử dụng Selection Sort?

Nên dùng Selection Sort khi:

- Bạn đang học thuật toán sắp xếp cơ bản.
- Bạn muốn hiểu pattern "chọn phần tử tốt nhất còn lại".
- Dữ liệu rất nhỏ.
- Số lần ghi/đổi chỗ cần ít hơn Bubble Sort.
- Bạn cần thuật toán dễ nhớ, dễ viết tay, không cần thêm bộ nhớ.

Không nên dùng Selection Sort khi:

- Dữ liệu lớn.
- Cần hiệu năng tốt.
- Dữ liệu gần sắp xếp và bạn muốn tận dụng điều đó, vì Selection Sort vẫn phải tìm min qua phần còn lại.
- Cần thuật toán ổn định mặc định.
- Có thể dùng hàm sort có sẵn của ngôn ngữ.

Quy tắc thực tế:

> Học Selection Sort để hiểu cách chọn phần tử nhỏ nhất/lớn nhất theo từng lượt. Khi làm việc thật, ưu tiên hàm sort có sẵn hoặc thuật toán hiệu quả hơn.

---

## 7. Độ phức tạp

### Thời gian

| Trường hợp | Độ phức tạp | Giải thích |
| ---------- | :---------: | ---------- |
| Tốt nhất | O(n²) | Dù mảng đã sắp xếp, vẫn phải tìm min trong đoạn còn lại |
| Trung bình | O(n²) | Mỗi lượt vẫn quét phần chưa sắp xếp |
| Xấu nhất | O(n²) | Mảng ngược thứ tự vẫn cần số lần so sánh tương tự |

Selection Sort không thích nghi với dữ liệu đã gần sắp xếp. Đây là điểm khác Bubble Sort có `swapped` và Insertion Sort.

### Bộ nhớ

| Phiên bản | Độ phức tạp bộ nhớ | Giải thích |
| -------- | :----------------: | ---------- |
| Đổi trực tiếp trên mảng | O(1) | Chỉ cần `minIndex` và biến tạm |

### Số lần so sánh

Selection Sort luôn thực hiện:

```text
(n - 1) + (n - 2) + ... + 1 = n * (n - 1) / 2
```

Vì vậy độ phức tạp thời gian là:

```text
O(n²)
```

Ví dụ với `n = 5`:

```text
4 + 3 + 2 + 1 = 10 lần so sánh
```

### Số lần swap

Selection Sort có tối đa:

```text
n - 1 lần swap
```

Với phiên bản có kiểm tra `if minIndex != i`, số lần swap có thể ít hơn.

Điều này làm Selection Sort khác Bubble Sort:

- Bubble Sort có thể swap rất nhiều lần.
- Selection Sort mỗi lượt tối đa chỉ swap 1 lần.

---

## 8. Vì sao Selection Sort không ổn định mặc định?

Xét danh sách có phần tử bằng nhau:

```text
[(2, "A"), (2, "B"), (1, "X")]
```

Sắp xếp tăng dần theo số.

Ở lượt đầu:

- Min là `(1, "X")`.
- Đổi nó với phần tử đầu tiên `(2, "A")`.

Kết quả:

```text
[(1, "X"), (2, "B"), (2, "A")]
```

Ban đầu `(2, "A")` đứng trước `(2, "B")`, nhưng sau khi sort thì `(2, "B")` đứng trước `(2, "A")`.

Vì vậy Selection Sort bản đổi chỗ trực tiếp là **không ổn định**.

### Có thể làm Selection Sort ổn định không?

Có, nhưng phải thay thao tác swap bằng thao tác:

1. Lấy phần tử nhỏ nhất ra.
2. Dịch các phần tử ở giữa sang phải.
3. Chèn phần tử nhỏ nhất vào vị trí `i`.

Cách này giữ được thứ tự tương đối, nhưng số lần dịch phần tử tăng lên và code phức tạp hơn.

---

## 9. Selection Sort giảm dần

Nếu muốn sắp xếp giảm dần, thay vì tìm phần tử nhỏ nhất, ta tìm phần tử lớn nhất.

Pseudocode:

```text
selectionSortDescending(arr):
    n = length(arr)

    for i from 0 to n - 2:
        maxIndex = i

        for j from i + 1 to n - 1:
            if arr[j] > arr[maxIndex]:
                maxIndex = j

        if maxIndex != i:
            swap arr[i] and arr[maxIndex]
```

Ví dụ:

```text
[5, 1, 4, 2, 8]

Lượt 1: chọn 8 -> [8, 1, 4, 2, 5]
Lượt 2: chọn 5 -> [8, 5, 4, 2, 1]
Lượt 3: chọn 4 -> [8, 5, 4, 2, 1]
Lượt 4: chọn 2 -> [8, 5, 4, 2, 1]
```

Kết quả:

```text
[8, 5, 4, 2, 1]
```

---

## 10. Lỗi thường gặp

### 10.1 Quên reset `minIndex`

Sai:

```text
minIndex = 0

for i from 0 to n - 2:
    ...
```

Đúng:

```text
for i from 0 to n - 2:
    minIndex = i
```

Mỗi lượt phải đặt `minIndex = i` vì đoạn chưa sắp xếp bắt đầu từ vị trí `i`.

### 10.2 Vòng trong bắt đầu sai vị trí

Sai:

```text
for j from 0 to n - 1:
```

Đúng:

```text
for j from i + 1 to n - 1:
```

Không cần kiểm tra lại phần bên trái vì phần đó đã sắp xếp xong.

### 10.3 Đổi chỗ ngay khi thấy phần tử nhỏ hơn

Sai về tinh thần Selection Sort:

```text
if arr[j] < arr[i]:
    swap arr[i] and arr[j]
```

Cách này vẫn có thể sắp xếp được trong nhiều trường hợp, nhưng không còn đúng mô hình "tìm min xong rồi swap một lần".

Đúng:

```text
if arr[j] < arr[minIndex]:
    minIndex = j

swap arr[i] and arr[minIndex]
```

### 10.4 Nhầm Selection Sort với Bubble Sort

Bubble Sort:

```text
So sánh cặp kề nhau và đổi nhiều lần trong một lượt.
```

Selection Sort:

```text
Tìm min trong toàn bộ đoạn chưa sắp xếp, rồi đổi tối đa một lần trong một lượt.
```

### 10.5 Quên comparator khi sort số trong TypeScript

Sai:

```typescript
[10, 2, 1].sort(); // [1, 10, 2]
```

Đúng:

```typescript
[10, 2, 1].sort((a, b) => a - b); // [1, 2, 10]
```

---

## 11. So sánh Selection Sort với Bubble Sort

| Tiêu chí | Bubble Sort | Selection Sort |
| -------- | ----------- | -------------- |
| Ý tưởng | Đổi các cặp kề nhau sai thứ tự | Chọn phần tử nhỏ nhất còn lại |
| Sau mỗi lượt | Phần tử lớn nhất nổi về cuối | Phần tử nhỏ nhất về đầu |
| Số lần so sánh | O(n²), có thể O(n) nếu tối ưu `swapped` và mảng đã sorted | Luôn O(n²) |
| Số lần swap | Có thể nhiều | Tối đa `n - 1` |
| Ổn định | Có, nếu chỉ đổi khi `>` | Không mặc định |
| Tốt với mảng gần sorted | Có thể tốt hơn nếu có `swapped` | Không tận dụng được |
| Dễ học | Rất dễ | Rất dễ |

Nói ngắn gọn:

- Bubble Sort giống như "đẩy dần phần tử lớn sang phải".
- Selection Sort giống như "chọn đúng phần tử nhỏ nhất cho từng vị trí từ trái sang phải".

---

## 12. So sánh nhanh với một số thuật toán khác

| Thuật toán | Tốt nhất | Trung bình | Xấu nhất | Bộ nhớ | Ổn định | Ghi chú |
| ---------- | :------: | :--------: | :------: | :----: | :-----: | ------- |
| Bubble Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Dễ học, có thể dừng sớm |
| Selection Sort | O(n²) | O(n²) | O(n²) | O(1) | Không mặc định | Ít swap |
| Insertion Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Tốt với mảng nhỏ/gần sắp xếp |
| Merge Sort | O(n log n) | O(n log n) | O(n log n) | O(n) | Có | Ổn định, cần thêm bộ nhớ |
| Quick Sort | O(n log n) | O(n log n) | O(n²) | O(log n) | Không mặc định | Rất nhanh nếu chọn pivot tốt |
| Heap Sort | O(n log n) | O(n log n) | O(n log n) | O(1) | Không | Đảm bảo xấu nhất tốt |

---

## 13. Bài tập tự luyện

1. Viết Selection Sort sắp xếp giảm dần.
2. Đếm số lần so sánh và số lần swap khi sort `[5, 1, 4, 2, 8]`.
3. Sửa code để trả về mảng mới, không thay đổi mảng gốc.
4. Sắp xếp danh sách object theo thuộc tính `age`.
5. Viết phiên bản Selection Sort ổn định bằng cách dịch phần tử thay vì swap.
6. So sánh số lần swap giữa Bubble Sort và Selection Sort trên mảng `[5, 4, 3, 2, 1]`.
7. Giải thích vì sao Selection Sort vẫn O(n²) khi mảng đã được sắp xếp.

---

## 14. Tóm tắt

Selection Sort là thuật toán sắp xếp cơ bản, dễ hiểu:

- Mỗi lượt tìm phần tử nhỏ nhất trong đoạn chưa sắp xếp.
- Đổi phần tử nhỏ nhất đó về đầu đoạn chưa sắp xếp.
- Sau mỗi lượt, một vị trí bên trái được cố định đúng.
- Thời gian luôn là `O(n²)` trong tốt nhất, trung bình và xấu nhất.
- Bộ nhớ phụ là `O(1)`.
- Ít swap hơn Bubble Sort.
- Không ổn định mặc định do thao tác đổi chỗ trực tiếp.

Selection Sort rất tốt để học tư duy sắp xếp, nhưng không phải lựa chọn tốt cho dữ liệu lớn. Khi làm thực tế, hãy dùng hàm sort có sẵn của ngôn ngữ hoặc thuật toán hiệu quả hơn.
