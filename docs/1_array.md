# Array Guide

Bài viết này giải thích **Array** từ khái niệm, nguyên lý hoạt động, mô phỏng trực quan, cách tự triển khai **Dynamic Array** bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các hàm/cấu trúc có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

Ngoài mảng cơ bản, bài này cũng có phần **Prefix Sums** vì đây là kỹ thuật rất quan trọng khi giải bài mảng.

> Chủ đề Linked List được tách sang bài riêng: [[2_linked_list]]

---

## 1. Khái niệm

**Array** là cấu trúc dữ liệu lưu nhiều phần tử theo thứ tự, mỗi phần tử được truy cập bằng **chỉ số**.

Thông thường, mảng có các đặc điểm:

- Các phần tử nằm liên tiếp trong bộ nhớ.
- Chỉ số thường bắt đầu từ `0`.
- Truy cập theo chỉ số rất nhanh: `arr[i]`.
- Phù hợp khi cần lưu danh sách phần tử và truy cập ngẫu nhiên.

Ví dụ:

```text
index:  0   1   2   3   4
value: 10  20  30  40  50
```

Nếu muốn lấy phần tử ở index `2`:

```text
arr[2] = 30
```

### Array tĩnh và Dynamic Array

Có 2 nhóm cần phân biệt:

| Loại | Ý nghĩa | Ví dụ |
| ---- | ------- | ----- |
| Array tĩnh | Kích thước cố định sau khi tạo | `int[]` trong C#, Java; `int a[5]` trong C++ |
| Dynamic Array | Có thể tự mở rộng khi thêm phần tử | `List<T>` trong C#, `list` trong Python, `Array` trong TypeScript, `ArrayList` trong Java, `vector` trong C++ |

Dynamic Array vẫn thường dùng mảng bên trong, nhưng khi đầy thì cấp phát vùng nhớ lớn hơn và copy dữ liệu sang.

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Truy cập theo chỉ số | Rất nhanh, O(1) |
| Duyệt toàn bộ | O(n) |
| Tìm kiếm khi chưa sắp xếp | O(n) |
| Chèn/xóa ở cuối dynamic array | O(1) khấu hao |
| Chèn/xóa ở đầu hoặc giữa | O(n) |
| Bộ nhớ | Liên tục hoặc gần liên tục tùy runtime |
| Phù hợp với cache CPU | Tốt |

---

## 2. Nguyên lý hoạt động

### 2.1 Truy cập theo chỉ số

Vì các phần tử nằm liên tiếp, địa chỉ của phần tử thứ `i` có thể tính trực tiếp:

```text
address(i) = base_address + i * size_of_element
```

Ví dụ mảng `int` bắt đầu ở địa chỉ `1000`, mỗi `int` chiếm `4` byte:

```text
arr[0] -> 1000 + 0 * 4 = 1000
arr[1] -> 1000 + 1 * 4 = 1004
arr[2] -> 1000 + 2 * 4 = 1008
```

Vì tính được ngay địa chỉ, truy cập `arr[i]` là **O(1)**.

### 2.2 Cập nhật phần tử

Gán giá trị mới vào một index:

```text
arr[i] = newValue
```

Nếu index hợp lệ, thao tác này cũng là **O(1)**.

### 2.3 Duyệt mảng

Duyệt mảng nghĩa là đi qua từng phần tử:

```text
for i from 0 to n - 1:
    visit arr[i]
```

Vì phải đi qua `n` phần tử, độ phức tạp là **O(n)**.

### 2.4 Tìm kiếm trong mảng chưa sắp xếp

Nếu mảng chưa sắp xếp, muốn tìm một giá trị thì thường phải kiểm tra từ trái sang phải:

```text
for i from 0 to n - 1:
    if arr[i] == target:
        return i
```

Trường hợp xấu nhất phải duyệt hết mảng, nên độ phức tạp là **O(n)**.

### 2.5 Chèn vào giữa mảng

Muốn chèn `25` vào index `2`:

```text
Ban đầu:
index:  0   1   2   3   4
value: 10  20  30  40  50

Sau khi chèn 25 vào index 2:
index:  0   1   2   3   4   5
value: 10  20  25  30  40  50
```

Các phần tử từ index `2` trở đi phải dịch sang phải:

```text
50 -> index 5
40 -> index 4
30 -> index 3
25 -> index 2
```

Vì có thể phải dịch nhiều phần tử, chèn ở giữa là **O(n)**.

### 2.6 Xóa ở giữa mảng

Muốn xóa phần tử ở index `1`:

```text
Ban đầu:
[10, 20, 30, 40, 50]

Xóa 20:
[10, 30, 40, 50]
```

Các phần tử phía sau phải dịch sang trái:

```text
30 -> index 1
40 -> index 2
50 -> index 3
```

Vì có thể phải dịch nhiều phần tử, xóa ở giữa là **O(n)**.

---

## 3. Mô phỏng

### 3.1 Mô phỏng truy cập `arr[3]`

```text
index:      0      1      2      3      4
value:     10     20     30     40     50
address: 1000   1004   1008   1012   1016
                             ^
                           arr[3]
```

Để lấy `arr[3]`, máy tính không cần duyệt từ đầu. Nó tính:

```text
base_address + 3 * size_of_element
```

### 3.2 Sơ đồ chèn phần tử

```mermaid
flowchart TD
    A["Bắt đầu với mảng và index cần chèn"] --> B{"Mảng còn chỗ trống không?"}
    B -- "Không" --> C["Tăng capacity và copy dữ liệu sang vùng mới"]
    B -- "Có" --> D["Dịch các phần tử từ cuối về index sang phải"]
    C --> D
    D --> E["Gán giá trị mới vào index"]
    E --> F["Tăng size"]
    F --> G["Hoàn tất"]
```

### 3.3 Mô phỏng chèn `25` vào index `2`

```text
Ban đầu:
[10, 20, 30, 40, 50, _]

Dịch từ phải sang trái:
[10, 20, 30, 40, 50, 50]
[10, 20, 30, 40, 40, 50]
[10, 20, 30, 30, 40, 50]

Gán 25:
[10, 20, 25, 30, 40, 50]
```

Phải dịch từ phải sang trái để không ghi đè mất dữ liệu.

### 3.4 Mô phỏng xóa index `1`

```text
Ban đầu:
[10, 20, 30, 40, 50]

Dịch từ trái sang phải:
[10, 30, 30, 40, 50]
[10, 30, 40, 40, 50]
[10, 30, 40, 50, 50]

Giảm size:
[10, 30, 40, 50]
```

### 3.5 Mô phỏng Dynamic Array resize

Giả sử dynamic array có:

```text
size = 4
capacity = 4
data = [10, 20, 30, 40]
```

Thêm `50` vào cuối, nhưng mảng đã đầy.

```text
Bước 1: cấp vùng mới, capacity gấp đôi
old: [10, 20, 30, 40]
new: [_,  _,  _,  _,  _,  _,  _,  _]

Bước 2: copy dữ liệu cũ
new: [10, 20, 30, 40, _, _, _, _]

Bước 3: append phần tử mới
new: [10, 20, 30, 40, 50, _, _, _]

size = 5
capacity = 8
```

Resize tốn **O(n)** ở lần đó, nhưng vì capacity thường nhân đôi, append cuối có độ phức tạp trung bình khấu hao là **O(1)**.

---

## 4. Cách triển khai thủ công Dynamic Array

Mảng tĩnh có kích thước cố định. Để hiểu cách `List`, `list`, `ArrayList`, `vector` hoạt động, ta tự viết một **Dynamic Array** đơn giản với các thao tác:

- `Get(index)`: lấy phần tử.
- `Set(index, value)`: cập nhật phần tử.
- `Append(value)`: thêm cuối.
- `Insert(index, value)`: chèn vào vị trí bất kỳ.
- `RemoveAt(index)`: xóa tại vị trí.
- `Resize(newCapacity)`: tăng capacity khi đầy.

### 4.1 C#

```csharp
using System;

public class DynamicArray<T>
{
    private T[] data;
    private int size;

    public DynamicArray()
    {
        data = new T[1];
        size = 0;
    }

    public int Count => size;
    public int Capacity => data.Length;

    public T Get(int index)
    {
        CheckIndex(index);
        return data[index];
    }

    public void Set(int index, T value)
    {
        CheckIndex(index);
        data[index] = value;
    }

    public void Append(T value)
    {
        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        data[size] = value;
        size++;
    }

    public void Insert(int index, T value)
    {
        if (index < 0 || index > size)
        {
            throw new IndexOutOfRangeException();
        }

        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        for (int i = size; i > index; i--)
        {
            data[i] = data[i - 1];
        }

        data[index] = value;
        size++;
    }

    public T RemoveAt(int index)
    {
        CheckIndex(index);
        T removed = data[index];

        for (int i = index; i < size - 1; i++)
        {
            data[i] = data[i + 1];
        }

        data[size - 1] = default!;
        size--;
        return removed;
    }

    private void Resize(int newCapacity)
    {
        T[] newData = new T[newCapacity];

        for (int i = 0; i < size; i++)
        {
            newData[i] = data[i];
        }

        data = newData;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new IndexOutOfRangeException();
        }
    }
}

public class Program
{
    public static void Main()
    {
        var arr = new DynamicArray<int>();
        arr.Append(10);
        arr.Append(20);
        arr.Append(40);
        arr.Insert(2, 30);
        arr.RemoveAt(1);

        for (int i = 0; i < arr.Count; i++)
        {
            Console.Write(arr.Get(i) + " ");
        }
    }
}
```

### 4.2 Python

```python
class DynamicArray:
    def __init__(self):
        self._data = [None]
        self._size = 0

    def __len__(self):
        return self._size

    @property
    def capacity(self):
        return len(self._data)

    def get(self, index):
        self._check_index(index)
        return self._data[index]

    def set(self, index, value):
        self._check_index(index)
        self._data[index] = value

    def append(self, value):
        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        self._data[self._size] = value
        self._size += 1

    def insert(self, index, value):
        if index < 0 or index > self._size:
            raise IndexError("index out of range")

        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        for i in range(self._size, index, -1):
            self._data[i] = self._data[i - 1]

        self._data[index] = value
        self._size += 1

    def remove_at(self, index):
        self._check_index(index)
        removed = self._data[index]

        for i in range(index, self._size - 1):
            self._data[i] = self._data[i + 1]

        self._data[self._size - 1] = None
        self._size -= 1
        return removed

    def _resize(self, new_capacity):
        new_data = [None] * new_capacity

        for i in range(self._size):
            new_data[i] = self._data[i]

        self._data = new_data

    def _check_index(self, index):
        if index < 0 or index >= self._size:
            raise IndexError("index out of range")


arr = DynamicArray()
arr.append(10)
arr.append(20)
arr.append(40)
arr.insert(2, 30)
arr.remove_at(1)

for i in range(len(arr)):
    print(arr.get(i), end=" ")
```

### 4.3 TypeScript

```typescript
class DynamicArray<T> {
  private data: Array<T | undefined>;
  private size: number;

  constructor() {
    this.data = new Array(1);
    this.size = 0;
  }

  get length(): number {
    return this.size;
  }

  get capacity(): number {
    return this.data.length;
  }

  get(index: number): T {
    this.checkIndex(index);
    return this.data[index] as T;
  }

  set(index: number, value: T): void {
    this.checkIndex(index);
    this.data[index] = value;
  }

  append(value: T): void {
    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    this.data[this.size] = value;
    this.size++;
  }

  insert(index: number, value: T): void {
    if (index < 0 || index > this.size) {
      throw new RangeError("index out of range");
    }

    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    for (let i = this.size; i > index; i--) {
      this.data[i] = this.data[i - 1];
    }

    this.data[index] = value;
    this.size++;
  }

  removeAt(index: number): T {
    this.checkIndex(index);
    const removed = this.data[index] as T;

    for (let i = index; i < this.size - 1; i++) {
      this.data[i] = this.data[i + 1];
    }

    this.data[this.size - 1] = undefined;
    this.size--;
    return removed;
  }

  private resize(newCapacity: number): void {
    const newData = new Array<T | undefined>(newCapacity);

    for (let i = 0; i < this.size; i++) {
      newData[i] = this.data[i];
    }

    this.data = newData;
  }

  private checkIndex(index: number): void {
    if (index < 0 || index >= this.size) {
      throw new RangeError("index out of range");
    }
  }
}

const arr = new DynamicArray<number>();
arr.append(10);
arr.append(20);
arr.append(40);
arr.insert(2, 30);
arr.removeAt(1);

for (let i = 0; i < arr.length; i++) {
  console.log(arr.get(i));
}
```

### 4.4 Java

```java
public class DynamicArray<T> {
    private Object[] data;
    private int size;

    public DynamicArray() {
        data = new Object[1];
        size = 0;
    }

    public int size() {
        return size;
    }

    public int capacity() {
        return data.length;
    }

    @SuppressWarnings("unchecked")
    public T get(int index) {
        checkIndex(index);
        return (T) data[index];
    }

    public void set(int index, T value) {
        checkIndex(index);
        data[index] = value;
    }

    public void append(T value) {
        if (size == data.length) {
            resize(data.length * 2);
        }

        data[size] = value;
        size++;
    }

    public void insert(int index, T value) {
        if (index < 0 || index > size) {
            throw new IndexOutOfBoundsException();
        }

        if (size == data.length) {
            resize(data.length * 2);
        }

        for (int i = size; i > index; i--) {
            data[i] = data[i - 1];
        }

        data[index] = value;
        size++;
    }

    @SuppressWarnings("unchecked")
    public T removeAt(int index) {
        checkIndex(index);
        T removed = (T) data[index];

        for (int i = index; i < size - 1; i++) {
            data[i] = data[i + 1];
        }

        data[size - 1] = null;
        size--;
        return removed;
    }

    private void resize(int newCapacity) {
        Object[] newData = new Object[newCapacity];

        for (int i = 0; i < size; i++) {
            newData[i] = data[i];
        }

        data = newData;
    }

    private void checkIndex(int index) {
        if (index < 0 || index >= size) {
            throw new IndexOutOfBoundsException();
        }
    }

    public static void main(String[] args) {
        DynamicArray<Integer> arr = new DynamicArray<>();
        arr.append(10);
        arr.append(20);
        arr.append(40);
        arr.insert(2, 30);
        arr.removeAt(1);

        for (int i = 0; i < arr.size(); i++) {
            System.out.print(arr.get(i) + " ");
        }
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <stdexcept>
using namespace std;

template <typename T>
class DynamicArray {
private:
    T* data;
    int sizeValue;
    int capacityValue;

    void resize(int newCapacity) {
        T* newData = new T[newCapacity];

        for (int i = 0; i < sizeValue; i++) {
            newData[i] = data[i];
        }

        delete[] data;
        data = newData;
        capacityValue = newCapacity;
    }

    void checkIndex(int index) const {
        if (index < 0 || index >= sizeValue) {
            throw out_of_range("index out of range");
        }
    }

public:
    DynamicArray() {
        capacityValue = 1;
        sizeValue = 0;
        data = new T[capacityValue];
    }

    ~DynamicArray() {
        delete[] data;
    }

    int size() const {
        return sizeValue;
    }

    int capacity() const {
        return capacityValue;
    }

    T get(int index) const {
        checkIndex(index);
        return data[index];
    }

    void set(int index, T value) {
        checkIndex(index);
        data[index] = value;
    }

    void append(T value) {
        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        data[sizeValue] = value;
        sizeValue++;
    }

    void insert(int index, T value) {
        if (index < 0 || index > sizeValue) {
            throw out_of_range("index out of range");
        }

        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        for (int i = sizeValue; i > index; i--) {
            data[i] = data[i - 1];
        }

        data[index] = value;
        sizeValue++;
    }

    T removeAt(int index) {
        checkIndex(index);
        T removed = data[index];

        for (int i = index; i < sizeValue - 1; i++) {
            data[i] = data[i + 1];
        }

        sizeValue--;
        return removed;
    }
};

int main() {
    DynamicArray<int> arr;
    arr.append(10);
    arr.append(20);
    arr.append(40);
    arr.insert(2, 30);
    arr.removeAt(1);

    for (int i = 0; i < arr.size(); i++) {
        cout << arr.get(i) << " ";
    }

    return 0;
}
```

---

## 5. Hàm/cấu trúc có sẵn trong từng ngôn ngữ

Khi làm thực tế, bạn thường dùng cấu trúc có sẵn thay vì tự viết Dynamic Array.

### C#

```csharp
int[] fixedArray = { 10, 20, 30 };
Console.WriteLine(fixedArray[1]); // 20

var list = new List<int> { 10, 20, 30 };
list.Add(40);        // thêm cuối
list.Insert(1, 15);  // chèn vào index 1
list.RemoveAt(2);    // xóa tại index 2
list.Sort();         // sắp xếp
```

Ghi nhớ:

- `T[]` là mảng kích thước cố định.
- `List<T>` là dynamic array phổ biến nhất.
- `Count` là số phần tử đang dùng.
- `Capacity` là sức chứa hiện tại của `List<T>`.

### Python

```python
arr = [10, 20, 30]
print(arr[1])     # 20

arr.append(40)    # thêm cuối
arr.insert(1, 15) # chèn vào index 1
arr.pop(2)        # xóa tại index 2
arr.sort()        # sắp xếp tại chỗ
```

Ghi nhớ:

- `list` trong Python là dynamic array.
- `append` trung bình O(1).
- `insert`, `pop(index)`, `del arr[index]` có thể O(n).
- `sorted(arr)` trả về list mới, `arr.sort()` sửa list gốc.

### TypeScript

```typescript
const arr: number[] = [10, 20, 30];
console.log(arr[1]);     // 20

arr.push(40);            // thêm cuối
arr.splice(1, 0, 15);    // chèn 15 vào index 1
arr.splice(2, 1);        // xóa 1 phần tử tại index 2
arr.sort((a, b) => a - b);
```

Ghi nhớ:

- `Array<T>` trong TypeScript/JavaScript là mảng động.
- `push` trung bình O(1).
- `splice` để chèn/xóa ở giữa, thường O(n).
- Sort số cần comparator `(a, b) => a - b`.

### Java

```java
import java.util.ArrayList;
import java.util.Arrays;

int[] fixedArray = { 10, 20, 30 };
System.out.println(fixedArray[1]); // 20

ArrayList<Integer> list = new ArrayList<>();
list.add(10);
list.add(20);
list.add(30);
list.add(1, 15);      // chèn vào index 1
list.remove(2);       // xóa tại index 2
list.sort(Integer::compareTo);

Arrays.sort(fixedArray);
```

Ghi nhớ:

- `int[]`, `String[]` là mảng kích thước cố định.
- `ArrayList<T>` là dynamic array.
- `Arrays.sort(array)` dùng cho mảng.
- `list.sort(comparator)` dùng cho `ArrayList`.

### C++

```cpp
#include <algorithm>
#include <array>
#include <vector>
using namespace std;

int fixedArray[] = { 10, 20, 30 };

array<int, 3> stdArray = { 10, 20, 30 };

vector<int> nums = { 10, 20, 30 };
nums.push_back(40);                 // thêm cuối
nums.insert(nums.begin() + 1, 15);   // chèn vào index 1
nums.erase(nums.begin() + 2);        // xóa tại index 2
sort(nums.begin(), nums.end());      // sắp xếp
```

Ghi nhớ:

- `int arr[n]` là mảng kiểu C, kích thước cố định.
- `std::array<T, N>` là mảng cố định nhưng an toàn hơn.
- `std::vector<T>` là dynamic array phổ biến nhất.
- `reserve(capacity)` giúp cấp trước bộ nhớ nếu biết số lượng phần tử.

---

## 6. Khi nào sử dụng Array?

Nên dùng Array hoặc Dynamic Array khi:

- Cần truy cập nhanh theo index.
- Dữ liệu có thứ tự rõ ràng.
- Thường xuyên duyệt toàn bộ danh sách.
- Thường thêm/xóa ở cuối.
- Cần lưu dữ liệu liên tục để tận dụng cache tốt.
- Dùng làm nền cho các kỹ thuật như Two Pointers, Sliding Window, Prefix Sums, Sorting, Binary Search.

Không nên ưu tiên Array khi:

- Thường xuyên chèn/xóa ở đầu hoặc giữa danh sách lớn.
- Cần tìm kiếm theo key cực nhanh, lúc đó Hash Table thường phù hợp hơn.
- Kích thước thay đổi liên tục nhưng cần chèn/xóa giữa rất nhiều, lúc đó có thể cân nhắc Linked List hoặc cấu trúc khác.
- Cần tránh copy lớn khi resize, hoặc dữ liệu quá lớn và cần quản lý bộ nhớ đặc biệt.

Quy tắc thực tế:

> Array là cấu trúc nền tảng nhất. Nếu chưa có lý do rõ ràng để dùng cấu trúc khác, hãy nghĩ đến Array/List/Vector trước.

---

## 7. Độ phức tạp

### 7.1 Array tĩnh

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| Truy cập `arr[i]` | O(1) | Tính địa chỉ trực tiếp |
| Cập nhật `arr[i] = x` | O(1) | Ghi trực tiếp vào vị trí |
| Duyệt toàn bộ | O(n) | Đi qua từng phần tử |
| Tìm kiếm chưa sắp xếp | O(n) | Có thể phải kiểm tra hết |
| Chèn vào giữa | O(n) | Phải dịch phần tử sang phải |
| Xóa ở giữa | O(n) | Phải dịch phần tử sang trái |

### 7.2 Dynamic Array

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| Truy cập theo index | O(1) | Giống array thường |
| Cập nhật theo index | O(1) | Ghi trực tiếp |
| Append cuối | O(1) khấu hao | Đa số là O(1), thỉnh thoảng resize O(n) |
| Append đúng lúc resize | O(n) | Phải copy dữ liệu sang vùng mới |
| Pop cuối | O(1) | Chỉ giảm size |
| Insert đầu/giữa | O(n) | Phải dịch phần tử |
| Remove đầu/giữa | O(n) | Phải dịch phần tử |

### 7.3 Vì sao append là O(1) khấu hao?

Nếu capacity nhân đôi mỗi khi đầy, tổng số lần copy khi thêm `n` phần tử là:

```text
1 + 2 + 4 + 8 + ... + n < 2n
```

Chia cho `n` lần append:

```text
2n / n = 2
```

Vì vậy trung bình mỗi lần append vẫn là **O(1)**.

---

## 8. Prefix Sums

**Prefix Sum** là kỹ thuật tiền xử lý mảng để trả lời tổng của một đoạn con trong **O(1)**.

### Ý tưởng

Tạo mảng `prefix` có độ dài `n + 1`:

```text
prefix[0] = 0
prefix[i] = arr[0] + arr[1] + ... + arr[i - 1]
```

Tổng đoạn từ index `l` đến `r`:

```text
sum(l..r) = prefix[r + 1] - prefix[l]
```

Ví dụ:

```text
arr    = [3, 1, 4, 1, 5]
prefix = [0, 3, 4, 8, 9, 14]

sum(1..3) = arr[1] + arr[2] + arr[3]
          = 1 + 4 + 1
          = 6

prefix[4] - prefix[1] = 9 - 3 = 6
```

### Sơ đồ trực giác

```text
arr:       [3, 1, 4, 1, 5]
prefix: [0, 3, 4, 8, 9, 14]
             |--------|
             l..r = 1..3

prefix[r + 1] = prefix[4] = tổng arr[0..3]
prefix[l]     = prefix[1] = tổng arr[0..0]

Hiệu của hai prefix = tổng arr[1..3]
```

### Triển khai Prefix Sum bằng 5 ngôn ngữ

#### C#

```csharp
static int[] BuildPrefix(int[] arr)
{
    int[] prefix = new int[arr.Length + 1];

    for (int i = 0; i < arr.Length; i++)
    {
        prefix[i + 1] = prefix[i] + arr[i];
    }

    return prefix;
}

static int RangeSum(int[] prefix, int left, int right)
{
    return prefix[right + 1] - prefix[left];
}

int[] arr = { 3, 1, 4, 1, 5 };
int[] prefix = BuildPrefix(arr);
Console.WriteLine(RangeSum(prefix, 1, 3)); // 6
```

#### Python

```python
def build_prefix(arr: list[int]) -> list[int]:
    prefix = [0] * (len(arr) + 1)

    for i, x in enumerate(arr):
        prefix[i + 1] = prefix[i] + x

    return prefix


def range_sum(prefix: list[int], left: int, right: int) -> int:
    return prefix[right + 1] - prefix[left]


arr = [3, 1, 4, 1, 5]
prefix = build_prefix(arr)
print(range_sum(prefix, 1, 3))  # 6
```

#### TypeScript

```typescript
function buildPrefix(arr: number[]): number[] {
  const prefix = new Array(arr.length + 1).fill(0);

  for (let i = 0; i < arr.length; i++) {
    prefix[i + 1] = prefix[i] + arr[i];
  }

  return prefix;
}

function rangeSum(prefix: number[], left: number, right: number): number {
  return prefix[right + 1] - prefix[left];
}

const arr = [3, 1, 4, 1, 5];
const prefix = buildPrefix(arr);
console.log(rangeSum(prefix, 1, 3)); // 6
```

#### Java

```java
public class PrefixSumExample {
    static int[] buildPrefix(int[] arr) {
        int[] prefix = new int[arr.length + 1];

        for (int i = 0; i < arr.length; i++) {
            prefix[i + 1] = prefix[i] + arr[i];
        }

        return prefix;
    }

    static int rangeSum(int[] prefix, int left, int right) {
        return prefix[right + 1] - prefix[left];
    }

    public static void main(String[] args) {
        int[] arr = { 3, 1, 4, 1, 5 };
        int[] prefix = buildPrefix(arr);
        System.out.println(rangeSum(prefix, 1, 3)); // 6
    }
}
```

#### C++

```cpp
#include <iostream>
#include <vector>
using namespace std;

vector<int> buildPrefix(const vector<int>& arr) {
    vector<int> prefix(arr.size() + 1, 0);

    for (int i = 0; i < static_cast<int>(arr.size()); i++) {
        prefix[i + 1] = prefix[i] + arr[i];
    }

    return prefix;
}

int rangeSum(const vector<int>& prefix, int left, int right) {
    return prefix[right + 1] - prefix[left];
}

int main() {
    vector<int> arr = { 3, 1, 4, 1, 5 };
    vector<int> prefix = buildPrefix(arr);
    cout << rangeSum(prefix, 1, 3); // 6
    return 0;
}
```

### Độ phức tạp Prefix Sum

| Thao tác | Độ phức tạp |
| -------- | :---------: |
| Xây mảng prefix | O(n) |
| Truy vấn tổng đoạn | O(1) |
| Bộ nhớ phụ | O(n) |

### Khi nào dùng Prefix Sum?

Dùng Prefix Sum khi:

- Có nhiều truy vấn tổng đoạn.
- Cần tính nhanh tổng `arr[l..r]`.
- Bài toán liên quan đến subarray sum.
- Dữ liệu ít thay đổi sau khi tiền xử lý.

Không phù hợp khi:

- Mảng bị cập nhật giá trị liên tục và vẫn cần hỏi tổng đoạn nhiều lần. Khi đó có thể cần Fenwick Tree hoặc Segment Tree.

---

## 9. Lỗi thường gặp

### 9.1 Nhầm index bắt đầu từ 1

Đa số ngôn ngữ phổ biến dùng index bắt đầu từ `0`.

```text
arr = [10, 20, 30]
arr[0] = 10
arr[1] = 20
arr[2] = 30
```

Không có `arr[3]` vì index cuối là `length - 1`.

### 9.2 Truy cập vượt biên

Sai:

```text
for i from 0 to n:
    print arr[i]
```

Đúng:

```text
for i from 0 to n - 1:
    print arr[i]
```

Trong code thực tế:

```text
i < n
```

không phải:

```text
i <= n
```

### 9.3 Chèn sai chiều dịch

Khi chèn vào giữa, phải dịch từ phải sang trái:

```text
for i from size down to index + 1:
    arr[i] = arr[i - 1]
```

Nếu dịch từ trái sang phải, bạn sẽ ghi đè mất dữ liệu.

### 9.4 Xóa sai chiều dịch

Khi xóa ở giữa, phải dịch từ trái sang phải:

```text
for i from index to size - 2:
    arr[i] = arr[i + 1]
```

### 9.5 Nhầm `size` và `capacity`

```text
size     = số phần tử đang dùng
capacity = số ô đã cấp phát
```

Ví dụ:

```text
data = [10, 20, 30, _, _, _, _, _]
size = 3
capacity = 8
```

Không được duyệt đến `capacity` nếu chỉ muốn xử lý phần tử thật.

### 9.6 Quên comparator khi sort số trong TypeScript

Sai:

```typescript
[10, 2, 1].sort(); // [1, 10, 2]
```

Đúng:

```typescript
[10, 2, 1].sort((a, b) => a - b); // [1, 2, 10]
```

### 9.7 Sai công thức Prefix Sum

Nếu dùng prefix có `prefix[0] = 0`, tổng đoạn `left..right` là:

```text
prefix[right + 1] - prefix[left]
```

Không phải:

```text
prefix[right] - prefix[left]
```

---

## 10. So sánh nhanh với cấu trúc khác

| Cấu trúc | Truy cập theo index | Tìm kiếm | Chèn/xóa giữa | Ghi chú |
| -------- | :-----------------: | :------: | :-----------: | ------- |
| Array / Dynamic Array | O(1) | O(n) | O(n) | Tốt cho truy cập index và duyệt |
| Linked List | O(n) | O(n) | O(1) nếu đã có node | Không tốt cho truy cập ngẫu nhiên |
| Hash Table | Không theo index | O(1) trung bình | O(1) trung bình | Tốt cho tìm theo key |
| Stack | Chỉ đỉnh stack | O(n) | O(1) ở đỉnh | LIFO |
| Queue | Chỉ đầu/cuối | O(n) | O(1) ở đầu/cuối | FIFO |

---

## 11. Bài tập tự luyện

1. Viết hàm tìm giá trị lớn nhất trong mảng.
2. Viết hàm đảo ngược mảng tại chỗ.
3. Viết hàm chèn một giá trị vào index bất kỳ.
4. Viết hàm xóa phần tử tại index bất kỳ.
5. Tự triển khai Dynamic Array có `append`, `insert`, `removeAt`, `get`, `set`.
6. Viết Prefix Sum để trả lời nhiều truy vấn tổng đoạn.
7. Dùng Prefix Sum để tìm tổng lớn nhất của subarray độ dài `k`.
8. So sánh thời gian khi append vào cuối và insert vào đầu một list/vector lớn.
9. Giải thích vì sao truy cập `arr[i]` là O(1).
10. Giải thích vì sao chèn vào giữa mảng là O(n).

---

## 12. Tóm tắt

Array là cấu trúc dữ liệu nền tảng nhất:

- Lưu phần tử theo thứ tự.
- Truy cập bằng index.
- Truy cập và cập nhật theo index là `O(1)`.
- Duyệt, tìm kiếm chưa sắp xếp là `O(n)`.
- Chèn/xóa ở giữa là `O(n)` vì phải dịch phần tử.
- Dynamic Array tự tăng capacity khi đầy.
- Append cuối Dynamic Array là `O(1)` khấu hao.
- Prefix Sum giúp trả lời tổng đoạn trong `O(1)` sau khi tiền xử lý `O(n)`.

Nắm chắc Array sẽ giúp học tốt các chủ đề tiếp theo như Two Pointers, Sliding Window, Sorting, Binary Search, Hashing và Dynamic Programming.
