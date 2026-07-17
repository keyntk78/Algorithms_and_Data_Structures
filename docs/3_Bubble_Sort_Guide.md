# Bubble Sort Guide

Bài viết này giải thích **Bubble Sort** từ ý tưởng, cách hoạt động, mô phỏng từng bước, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các hàm sắp xếp có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

---

## 1. Khái niệm

**Bubble Sort** là thuật toán sắp xếp đơn giản dựa trên việc **so sánh hai phần tử kề nhau** và **đổi chỗ nếu chúng sai thứ tự**.

Nếu sắp xếp tăng dần:

- So sánh `arr[i]` và `arr[i + 1]`.
- Nếu `arr[i] > arr[i + 1]` thì đổi chỗ.
- Sau mỗi lượt duyệt, phần tử lớn nhất trong đoạn chưa sắp xếp sẽ "nổi" dần về cuối mảng, giống như bong bóng nổi lên mặt nước.

Ví dụ:

```text
[5, 1, 4, 2, 8]

So sánh 5 và 1 -> đổi chỗ
[1, 5, 4, 2, 8]

So sánh 5 và 4 -> đổi chỗ
[1, 4, 5, 2, 8]

So sánh 5 và 2 -> đổi chỗ
[1, 4, 2, 5, 8]

So sánh 5 và 8 -> không đổi
[1, 4, 2, 5, 8]
```

Sau lượt đầu tiên, số `8` đã nằm đúng vị trí cuối cùng.

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Kiểu thuật toán | Sắp xếp bằng so sánh |
| Sắp xếp tại chỗ | Có, nếu đổi trực tiếp trên mảng |
| Ổn định | Có, nếu chỉ đổi khi `arr[i] > arr[i + 1]` |
| Dễ hiểu | Rất dễ |
| Hiệu quả với dữ liệu lớn | Không |
| Dùng trong thực tế | Hiếm, chủ yếu để học |

**Ổn định** nghĩa là nếu hai phần tử có giá trị bằng nhau, thứ tự ban đầu của chúng vẫn được giữ nguyên.

---

## 2. Nguyên lý hoạt động

Giả sử có mảng `n` phần tử.

Ở lượt duyệt thứ nhất:

- So sánh các cặp kề nhau từ trái sang phải.
- Đổi chỗ nếu cặp đó sai thứ tự.
- Sau lượt này, phần tử lớn nhất nằm ở cuối mảng.

Ở lượt duyệt thứ hai:

- Tiếp tục so sánh từ đầu mảng.
- Không cần xét phần tử cuối nữa vì nó đã đúng vị trí.
- Sau lượt này, phần tử lớn thứ hai nằm ở vị trí kế cuối.

Lặp lại như vậy cho đến khi mảng được sắp xếp.

### Pseudocode

```text
bubbleSort(arr):
    n = length(arr)

    for pass from 0 to n - 2:
        swapped = false

        for i from 0 to n - pass - 2:
            if arr[i] > arr[i + 1]:
                swap arr[i] and arr[i + 1]
                swapped = true

        if swapped == false:
            break
```

Biến `swapped` giúp dừng sớm nếu mảng đã được sắp xếp trước khi chạy hết tất cả các lượt.

---

## 3. Mô phỏng

Ví dụ sắp xếp tăng dần mảng:

```text
[5, 1, 4, 2, 8]
```

### Sơ đồ luồng

```mermaid
flowchart TD
    A["Bắt đầu"] --> B["Duyệt từ trái sang phải"]
    B --> C["So sánh arr[i] và arr[i + 1]"]
    C --> D{"arr[i] > arr[i + 1]?"}
    D -- "Có" --> E["Đổi chỗ hai phần tử"]
    D -- "Không" --> F["Giữ nguyên"]
    E --> G["Tăng i"]
    F --> G
    G --> H{"Còn cặp kề nhau chưa xét?"}
    H -- "Có" --> C
    H -- "Không" --> I["Một phần tử lớn nhất đã về cuối"]
    I --> J{"Có đổi chỗ trong lượt này không?"}
    J -- "Có" --> B
    J -- "Không" --> K["Mảng đã sắp xếp"]
```

### Mô phỏng từng lượt

#### Lượt 1

| So sánh | Hành động | Mảng sau bước đó |
| ------- | --------- | ---------------- |
| `5` và `1` | Đổi vì `5 > 1` | `[1, 5, 4, 2, 8]` |
| `5` và `4` | Đổi vì `5 > 4` | `[1, 4, 5, 2, 8]` |
| `5` và `2` | Đổi vì `5 > 2` | `[1, 4, 2, 5, 8]` |
| `5` và `8` | Không đổi | `[1, 4, 2, 5, 8]` |

Cuối lượt 1: `8` đã đúng vị trí.

```text
[1, 4, 2, 5, 8]
              ^
        đã đúng vị trí
```

#### Lượt 2

| So sánh | Hành động | Mảng sau bước đó |
| ------- | --------- | ---------------- |
| `1` và `4` | Không đổi | `[1, 4, 2, 5, 8]` |
| `4` và `2` | Đổi vì `4 > 2` | `[1, 2, 4, 5, 8]` |
| `4` và `5` | Không đổi | `[1, 2, 4, 5, 8]` |

Cuối lượt 2: `5` và `8` đã đúng vị trí.

```text
[1, 2, 4, 5, 8]
           ^  ^
        đã đúng
```

#### Lượt 3

| So sánh | Hành động | Mảng sau bước đó |
| ------- | --------- | ---------------- |
| `1` và `2` | Không đổi | `[1, 2, 4, 5, 8]` |
| `2` và `4` | Không đổi | `[1, 2, 4, 5, 8]` |

Không có lần đổi chỗ nào, thuật toán dừng sớm.

Kết quả:

```text
[1, 2, 4, 5, 8]
```

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây dùng biến `swapped` để tối ưu trường hợp mảng đã sắp xếp hoặc gần sắp xếp.

### 4.1 C#

```csharp
using System;

public class BubbleSortExample
{
    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;

        for (int pass = 0; pass < n - 1; pass++)
        {
            bool swapped = false;

            for (int i = 0; i < n - pass - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped)
            {
                break;
            }
        }
    }

    public static void Main()
    {
        int[] nums = { 5, 1, 4, 2, 8 };
        BubbleSort(nums);
        Console.WriteLine(string.Join(", ", nums));
    }
}
```

### 4.2 Python

```python
def bubble_sort(arr: list[int]) -> None:
    n = len(arr)

    for pass_index in range(n - 1):
        swapped = False

        for i in range(n - pass_index - 1):
            if arr[i] > arr[i + 1]:
                arr[i], arr[i + 1] = arr[i + 1], arr[i]
                swapped = True

        if not swapped:
            break


nums = [5, 1, 4, 2, 8]
bubble_sort(nums)
print(nums)
```

### 4.3 TypeScript

```typescript
function bubbleSort(arr: number[]): void {
  const n = arr.length;

  for (let pass = 0; pass < n - 1; pass++) {
    let swapped = false;

    for (let i = 0; i < n - pass - 1; i++) {
      if (arr[i] > arr[i + 1]) {
        const temp = arr[i];
        arr[i] = arr[i + 1];
        arr[i + 1] = temp;
        swapped = true;
      }
    }

    if (!swapped) {
      break;
    }
  }
}

const nums = [5, 1, 4, 2, 8];
bubbleSort(nums);
console.log(nums);
```

### 4.4 Java

```java
import java.util.Arrays;

public class BubbleSortExample {
    static void bubbleSort(int[] arr) {
        int n = arr.length;

        for (int pass = 0; pass < n - 1; pass++) {
            boolean swapped = false;

            for (int i = 0; i < n - pass - 1; i++) {
                if (arr[i] > arr[i + 1]) {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped) {
                break;
            }
        }
    }

    public static void main(String[] args) {
        int[] nums = { 5, 1, 4, 2, 8 };
        bubbleSort(nums);
        System.out.println(Arrays.toString(nums));
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <vector>
using namespace std;

void bubbleSort(vector<int>& arr) {
    int n = static_cast<int>(arr.size());

    for (int pass = 0; pass < n - 1; pass++) {
        bool swapped = false;

        for (int i = 0; i < n - pass - 1; i++) {
            if (arr[i] > arr[i + 1]) {
                int temp = arr[i];
                arr[i] = arr[i + 1];
                arr[i + 1] = temp;
                swapped = true;
            }
        }

        if (!swapped) {
            break;
        }
    }
}

int main() {
    vector<int> nums = { 5, 1, 4, 2, 8 };
    bubbleSort(nums);

    for (int x : nums) {
        cout << x << " ";
    }

    return 0;
}
```

---

## 5. Hàm sắp xếp có sẵn trong từng ngôn ngữ

Trong thực tế, nếu chỉ cần sắp xếp dữ liệu, bạn nên dùng hàm có sẵn của ngôn ngữ. Những hàm này thường được tối ưu tốt hơn Bubble Sort rất nhiều.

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
- Có thể truyền comparer nếu muốn sắp xếp tùy chỉnh.

### Python

```python
nums = [5, 1, 4, 2, 8]

nums.sort()          # sửa trực tiếp list
sorted_nums = sorted(nums)  # tạo list mới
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

- `Array.prototype.sort()` mặc định sắp xếp theo chuỗi.
- Với số, luôn truyền comparator `(a, b) => a - b`.

Ví dụ lỗi phổ biến:

```typescript
const nums = [10, 2, 1];
nums.sort();
console.log(nums); // [1, 10, 2], vì sort mặc định theo chuỗi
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
```

Ghi nhớ:

- `Arrays.sort(array)` dùng cho mảng.
- `Collections.sort(list)` hoặc `list.sort(...)` dùng cho `List`.
- Với object, có thể dùng `Comparator`.

### C++

```cpp
#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

vector<int> nums = { 5, 1, 4, 2, 8 };

sort(nums.begin(), nums.end());                  // tăng dần
sort(nums.begin(), nums.end(), greater<int>());  // giảm dần
stable_sort(nums.begin(), nums.end());           // giữ ổn định thứ tự phần tử bằng nhau
```

Ghi nhớ:

- `std::sort` là lựa chọn phổ biến nhất.
- `std::stable_sort` dùng khi cần giữ thứ tự tương đối của các phần tử bằng nhau.
- Với C++20 có thể dùng `std::ranges::sort(nums)`.

---

## 6. Khi nào sử dụng Bubble Sort?

Nên dùng Bubble Sort khi:

- Bạn đang học tư duy thuật toán cơ bản.
- Bạn muốn hiểu cách so sánh và đổi chỗ phần tử.
- Mảng rất nhỏ, ví dụ vài phần tử.
- Dữ liệu gần như đã sắp xếp và bạn dùng phiên bản có `swapped` để dừng sớm.
- Bạn cần minh họa khái niệm thuật toán ổn định, in-place, nested loop.

Không nên dùng Bubble Sort khi:

- Dữ liệu lớn.
- Cần hiệu năng tốt.
- Làm bài thi, phỏng vấn hoặc sản phẩm thật mà không bị yêu cầu cụ thể phải dùng Bubble Sort.
- Có thể dùng hàm sắp xếp có sẵn như `sort`, `sorted`, `Array.Sort`, `Arrays.sort`, `std::sort`.

Quy tắc thực tế:

> Học Bubble Sort để hiểu nền tảng, nhưng khi làm việc thật hãy ưu tiên hàm sắp xếp có sẵn hoặc thuật toán tốt hơn như Merge Sort, Quick Sort, Heap Sort, TimSort tùy ngữ cảnh.

---

## 7. Độ phức tạp

### Thời gian

| Trường hợp | Độ phức tạp | Giải thích |
| ---------- | :---------: | ---------- |
| Tốt nhất | O(n) | Mảng đã sắp xếp và có dùng `swapped` để dừng sớm |
| Trung bình | O(n²) | Vẫn phải so sánh nhiều cặp qua nhiều lượt |
| Xấu nhất | O(n²) | Mảng sắp xếp ngược hoàn toàn |

### Bộ nhớ

| Phiên bản | Độ phức tạp bộ nhớ | Giải thích |
| -------- | :----------------: | ---------- |
| Đổi trực tiếp trên mảng | O(1) | Chỉ cần biến tạm để swap |

### Số lần so sánh

Nếu không dừng sớm, số lần so sánh tối đa là:

```text
(n - 1) + (n - 2) + ... + 1 = n * (n - 1) / 2
```

Vì vậy độ phức tạp là:

```text
O(n²)
```

Ví dụ với `n = 5`:

```text
4 + 3 + 2 + 1 = 10 lần so sánh
```

---

## 8. Vì sao Bubble Sort ổn định?

Bubble Sort ổn định nếu điều kiện đổi chỗ là:

```text
arr[i] > arr[i + 1]
```

Khi hai phần tử bằng nhau, ví dụ `arr[i] == arr[i + 1]`, thuật toán không đổi chỗ chúng. Vì vậy thứ tự tương đối ban đầu được giữ nguyên.

Ví dụ:

```text
[(2, "A"), (1, "X"), (2, "B")]
```

Sau khi sắp xếp theo số:

```text
[(1, "X"), (2, "A"), (2, "B")]
```

`(2, "A")` vẫn đứng trước `(2, "B")`, giống thứ tự ban đầu.

Nếu đổi điều kiện thành:

```text
arr[i] >= arr[i + 1]
```

thì các phần tử bằng nhau cũng bị đổi chỗ, làm mất tính ổn định.

---

## 9. Biến thể tối ưu hơn

### 9.1 Dừng sớm bằng `swapped`

Đây là phiên bản đã dùng ở trên.

Nếu một lượt duyệt không có lần đổi chỗ nào, nghĩa là mảng đã sắp xếp và có thể dừng ngay.

```text
[1, 2, 3, 4, 5]
```

Với mảng đã sắp xếp, Bubble Sort tối ưu chỉ cần một lượt kiểm tra:

```text
O(n)
```

### 9.2 Ghi nhớ vị trí đổi cuối cùng

Sau mỗi lượt, nếu lần đổi chỗ cuối cùng xảy ra ở vị trí `lastSwap`, thì các phần tử sau vị trí đó đã đúng thứ tự. Lượt sau chỉ cần duyệt đến `lastSwap`.

Ý tưởng:

```text
end = n - 1

while end > 0:
    last_swap = 0

    for i from 0 to end - 1:
        if arr[i] > arr[i + 1]:
            swap
            last_swap = i

    end = last_swap
```

Biến thể này vẫn có trường hợp xấu nhất là `O(n²)`, nhưng có thể giảm số lần so sánh khi phần đuôi mảng đã sắp xếp.

---

## 10. Lỗi thường gặp

### 10.1 Sai giới hạn vòng lặp trong

Sai:

```text
for i from 0 to n - 1:
    compare arr[i] and arr[i + 1]
```

Khi `i = n - 1`, `arr[i + 1]` vượt khỏi mảng.

Đúng:

```text
for i from 0 to n - pass - 2:
    compare arr[i] and arr[i + 1]
```

### 10.2 Không giảm vùng cần duyệt

Sau mỗi lượt, phần tử lớn nhất trong vùng chưa sắp xếp đã về cuối. Vì vậy vòng trong nên chạy đến:

```text
n - pass - 1
```

Không cần so sánh lại phần đã chắc chắn đúng.

### 10.3 Làm mất tính ổn định

Nếu muốn Bubble Sort ổn định, chỉ đổi khi phần tử bên trái **lớn hơn** phần tử bên phải:

```text
arr[i] > arr[i + 1]
```

Không đổi khi bằng nhau.

### 10.4 Quên comparator khi sort số trong TypeScript

Sai:

```typescript
[10, 2, 1].sort(); // [1, 10, 2]
```

Đúng:

```typescript
[10, 2, 1].sort((a, b) => a - b); // [1, 2, 10]
```

---

## 11. So sánh nhanh với một số thuật toán khác

| Thuật toán | Tốt nhất | Trung bình | Xấu nhất | Bộ nhớ | Ổn định | Ghi chú |
| ---------- | :------: | :--------: | :------: | :----: | :-----: | ------- |
| Bubble Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Dễ học, chậm |
| Selection Sort | O(n²) | O(n²) | O(n²) | O(1) | Không mặc định | Ít swap hơn Bubble Sort |
| Insertion Sort | O(n) | O(n²) | O(n²) | O(1) | Có | Tốt với mảng nhỏ/gần sắp xếp |
| Merge Sort | O(n log n) | O(n log n) | O(n log n) | O(n) | Có | Ổn định, cần thêm bộ nhớ |
| Quick Sort | O(n log n) | O(n log n) | O(n²) | O(log n) | Không mặc định | Rất nhanh trong thực tế nếu chọn pivot tốt |
| Heap Sort | O(n log n) | O(n log n) | O(n log n) | O(1) | Không | Đảm bảo xấu nhất tốt |

---

## 12. Bài tập tự luyện

1. Viết Bubble Sort sắp xếp giảm dần.
2. Đếm số lần so sánh và số lần đổi chỗ khi sort `[5, 1, 4, 2, 8]`.
3. Sửa code để trả về mảng mới, không thay đổi mảng gốc.
4. Sắp xếp danh sách object theo một thuộc tính, ví dụ `age`.
5. Viết phiên bản ghi nhớ `lastSwap`.
6. So sánh số lần chạy giữa Bubble Sort thường và Bubble Sort có `swapped`.

---

## 13. Tóm tắt

Bubble Sort là thuật toán sắp xếp cơ bản, dễ học, dễ mô phỏng:

- So sánh từng cặp kề nhau.
- Nếu sai thứ tự thì đổi chỗ.
- Sau mỗi lượt, một phần tử lớn nhất nổi về cuối.
- Có thể tối ưu bằng `swapped` để dừng sớm.
- Tốt nhất `O(n)`, trung bình và xấu nhất `O(n²)`.
- Bộ nhớ phụ `O(1)`.
- Ổn định nếu chỉ đổi khi `arr[i] > arr[i + 1]`.

Nên hiểu Bubble Sort để nắm nền tảng, nhưng khi cần sắp xếp thật, hãy ưu tiên hàm có sẵn của ngôn ngữ hoặc thuật toán hiệu quả hơn.
