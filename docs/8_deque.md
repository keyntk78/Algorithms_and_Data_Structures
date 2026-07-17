# Deque Guide

Bài viết này giải thích **Deque** từ khái niệm, nguyên lý hoạt động, mô phỏng trực quan, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các cấu trúc/hàm có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

> Bài trước: [7_queue.md](7_queue.md)
>
> Lưu ý: `dequeue()` là thao tác lấy phần tử đầu Queue. **Deque** là cấu trúc dữ liệu khác, viết tắt của **Double-Ended Queue**.

---

## 1. Khái niệm

**Deque** đọc gần giống "deck", là viết tắt của:

```text
Double-Ended Queue
```

Nghĩa là **hàng đợi hai đầu**.

Khác với Queue thường chỉ:

- thêm ở cuối,
- lấy ở đầu,

Deque cho phép:

- thêm ở đầu,
- thêm ở cuối,
- xóa ở đầu,
- xóa ở cuối.

```text
front                         back
  |                            |
  v                            v
[10] <-> [20] <-> [30] <-> [40]
```

### Các thao tác chính

| Thao tác | Ý nghĩa |
| -------- | ------- |
| `pushFront(x)` | Thêm `x` vào đầu |
| `pushBack(x)` | Thêm `x` vào cuối |
| `popFront()` | Lấy và xóa phần tử đầu |
| `popBack()` | Lấy và xóa phần tử cuối |
| `peekFront()` | Xem phần tử đầu nhưng không xóa |
| `peekBack()` | Xem phần tử cuối nhưng không xóa |
| `isEmpty()` | Kiểm tra rỗng |
| `size()` | Số phần tử hiện có |

### Deque có thể đóng vai trò gì?

Deque có thể dùng như Stack:

```text
pushBack(x)
popBack()
```

Deque cũng có thể dùng như Queue:

```text
pushBack(x)
popFront()
```

Vì linh hoạt hai đầu, Deque rất hay dùng trong các bài như:

- Sliding Window Maximum.
- 0-1 BFS.
- Palindrome checking.
- Browser history hai chiều.
- Task scheduling hai đầu.

---

## 2. Nguyên lý hoạt động

Deque thường được cài bằng một trong hai cách:

| Cách cài | Ý tưởng |
| -------- | ------- |
| Circular Array | Dùng mảng vòng, `front`, `size`, `% capacity` |
| Doubly Linked List | Mỗi node có `prev` và `next` |

Trong bài này, phần tự triển khai dùng **circular dynamic array** vì nó gọn, cache tốt và giúp thấy rõ bản chất index vòng.

### 2.1 Circular Array

Ta lưu:

- `data`: mảng chứa phần tử.
- `front`: index của phần tử đầu.
- `size`: số phần tử hiện tại.
- `capacity`: độ dài mảng.

Vị trí thật của phần tử logic thứ `i`:

```text
realIndex = (front + i) % capacity
```

Index phần tử cuối:

```text
backIndex = (front + size - 1) % capacity
```

Index để thêm cuối:

```text
newBackIndex = (front + size) % capacity
```

Index để thêm đầu:

```text
newFrontIndex = (front - 1 + capacity) % capacity
```

Phần `+ capacity` giúp tránh index âm.

### 2.2 Push Back

Thêm vào cuối:

```text
rearIndex = (front + size) % capacity
data[rearIndex] = value
size++
```

Ví dụ:

```text
capacity = 5
front = 1
size = 3
data = [_, 10, 20, 30, _]

pushBack(40)

rearIndex = (1 + 3) % 5 = 4
data = [_, 10, 20, 30, 40]
```

### 2.3 Push Front

Thêm vào đầu:

```text
front = (front - 1 + capacity) % capacity
data[front] = value
size++
```

Ví dụ:

```text
capacity = 5
front = 1
size = 3
data = [_, 10, 20, 30, _]

pushFront(5)

front = (1 - 1 + 5) % 5 = 0
data = [5, 10, 20, 30, _]
```

### 2.4 Pop Front

Lấy phần tử đầu:

```text
value = data[front]
front = (front + 1) % capacity
size--
```

### 2.5 Pop Back

Lấy phần tử cuối:

```text
backIndex = (front + size - 1) % capacity
value = data[backIndex]
size--
```

---

## 3. Mô phỏng

### 3.1 Sơ đồ hoạt động

```mermaid
flowchart TD
    A["Bắt đầu"] --> B{"Thao tác là gì?"}
    B -- "pushFront(x)" --> C{"Deque đầy?"}
    C -- "Có" --> D["Resize"]
    C -- "Không" --> E["front = (front - 1 + capacity) % capacity"]
    D --> E
    E --> F["data[front] = x"]
    F --> G["size tăng 1"]
    B -- "pushBack(x)" --> H{"Deque đầy?"}
    H -- "Có" --> I["Resize"]
    H -- "Không" --> J["rear = (front + size) % capacity"]
    I --> J
    J --> K["data[rear] = x"]
    K --> G
    B -- "popFront()" --> L{"Deque rỗng?"}
    L -- "Có" --> M["Báo lỗi"]
    L -- "Không" --> N["Lấy data[front]"]
    N --> O["front = (front + 1) % capacity"]
    O --> P["size giảm 1"]
    B -- "popBack()" --> Q{"Deque rỗng?"}
    Q -- "Có" --> R["Báo lỗi"]
    Q -- "Không" --> S["back = (front + size - 1) % capacity"]
    S --> T["Lấy data[back]"]
    T --> P
```

### 3.2 Mô phỏng thao tác

Thực hiện:

```text
pushBack(10)
pushBack(20)
pushFront(5)
pushBack(30)
popFront()
popBack()
peekFront()
peekBack()
```

| Bước | Thao tác | Deque logic | Front | Back |
| ---- | -------- | ----------- | ----- | ---- |
| 1 | `pushBack(10)` | `[10]` | `10` | `10` |
| 2 | `pushBack(20)` | `[10, 20]` | `10` | `20` |
| 3 | `pushFront(5)` | `[5, 10, 20]` | `5` | `20` |
| 4 | `pushBack(30)` | `[5, 10, 20, 30]` | `5` | `30` |
| 5 | `popFront()` | `[10, 20, 30]` | `10` | `30` |
| 6 | `popBack()` | `[10, 20]` | `10` | `20` |
| 7 | `peekFront()` | `[10, 20]` | `10` | `20` |
| 8 | `peekBack()` | `[10, 20]` | `10` | `20` |

### 3.3 Hình dung hai đầu

```text
pushBack(10), pushBack(20), pushBack(30)

front                  back
  |                     |
  v                     v
[10] <-> [20] <-> [30]
```

```text
pushFront(5)

front                         back
  |                            |
  v                            v
[5] <-> [10] <-> [20] <-> [30]
```

```text
popBack()

front                  back
  |                     |
  v                     v
[5] <-> [10] <-> [20]
```

### 3.4 Mô phỏng wrap-around

```text
capacity = 5
data = [_, 10, 20, 30, _]
front = 1
size = 3

Deque logic = [10, 20, 30]
```

Thêm đầu `5`:

```text
front = (1 - 1 + 5) % 5 = 0
data = [5, 10, 20, 30, _]

Deque logic = [5, 10, 20, 30]
```

Xóa đầu hai lần:

```text
popFront() lấy 5
front = 1

popFront() lấy 10
front = 2

Deque logic = [20, 30]
```

Thêm cuối `40`, `50`, `60`:

```text
pushBack(40) -> index (2 + 2) % 5 = 4
data = [5, 10, 20, 30, 40]

pushBack(50) -> index (2 + 3) % 5 = 0
data = [50, 10, 20, 30, 40]

pushBack(60) -> index (2 + 4) % 5 = 1
data = [50, 60, 20, 30, 40]

Deque logic = [20, 30, 40, 50, 60]
```

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây tự triển khai Deque bằng **circular dynamic array**.

Các thao tác có:

- `PushFront`
- `PushBack`
- `PopFront`
- `PopBack`
- `PeekFront`
- `PeekBack`
- `IsEmpty`
- `Count`

### 4.1 C#

```csharp
using System;

public class ArrayDeque<T>
{
    private T[] data;
    private int front;
    private int size;

    public ArrayDeque()
    {
        data = new T[1];
        front = 0;
        size = 0;
    }

    public int Count => size;

    public bool IsEmpty()
    {
        return size == 0;
    }

    public void PushFront(T value)
    {
        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        front = (front - 1 + data.Length) % data.Length;
        data[front] = value;
        size++;
    }

    public void PushBack(T value)
    {
        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        int backIndex = (front + size) % data.Length;
        data[backIndex] = value;
        size++;
    }

    public T PopFront()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Deque is empty");
        }

        T value = data[front];
        data[front] = default!;
        front = (front + 1) % data.Length;
        size--;
        return value;
    }

    public T PopBack()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Deque is empty");
        }

        int backIndex = (front + size - 1) % data.Length;
        T value = data[backIndex];
        data[backIndex] = default!;
        size--;
        return value;
    }

    public T PeekFront()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Deque is empty");
        }

        return data[front];
    }

    public T PeekBack()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Deque is empty");
        }

        int backIndex = (front + size - 1) % data.Length;
        return data[backIndex];
    }

    private void Resize(int newCapacity)
    {
        T[] newData = new T[newCapacity];

        for (int i = 0; i < size; i++)
        {
            int oldIndex = (front + i) % data.Length;
            newData[i] = data[oldIndex];
        }

        data = newData;
        front = 0;
    }
}

public class Program
{
    public static void Main()
    {
        var deque = new ArrayDeque<int>();

        deque.PushBack(10);
        deque.PushBack(20);
        deque.PushFront(5);
        deque.PushBack(30);

        Console.WriteLine(deque.PopFront()); // 5
        Console.WriteLine(deque.PopBack());  // 30
        Console.WriteLine(deque.PeekFront()); // 10
        Console.WriteLine(deque.PeekBack());  // 20
    }
}
```

### 4.2 Python

```python
class ArrayDeque:
    def __init__(self):
        self._data = [None]
        self._front = 0
        self._size = 0

    def __len__(self):
        return self._size

    def is_empty(self):
        return self._size == 0

    def push_front(self, value):
        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        self._front = (self._front - 1 + len(self._data)) % len(self._data)
        self._data[self._front] = value
        self._size += 1

    def push_back(self, value):
        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        back_index = (self._front + self._size) % len(self._data)
        self._data[back_index] = value
        self._size += 1

    def pop_front(self):
        if self.is_empty():
            raise IndexError("deque is empty")

        value = self._data[self._front]
        self._data[self._front] = None
        self._front = (self._front + 1) % len(self._data)
        self._size -= 1
        return value

    def pop_back(self):
        if self.is_empty():
            raise IndexError("deque is empty")

        back_index = (self._front + self._size - 1) % len(self._data)
        value = self._data[back_index]
        self._data[back_index] = None
        self._size -= 1
        return value

    def peek_front(self):
        if self.is_empty():
            raise IndexError("deque is empty")

        return self._data[self._front]

    def peek_back(self):
        if self.is_empty():
            raise IndexError("deque is empty")

        back_index = (self._front + self._size - 1) % len(self._data)
        return self._data[back_index]

    def _resize(self, new_capacity):
        new_data = [None] * new_capacity

        for i in range(self._size):
            old_index = (self._front + i) % len(self._data)
            new_data[i] = self._data[old_index]

        self._data = new_data
        self._front = 0


deque = ArrayDeque()
deque.push_back(10)
deque.push_back(20)
deque.push_front(5)
deque.push_back(30)

print(deque.pop_front())  # 5
print(deque.pop_back())   # 30
print(deque.peek_front()) # 10
print(deque.peek_back())  # 20
```

### 4.3 TypeScript

```typescript
class ArrayDeque<T> {
  private data: Array<T | undefined>;
  private front: number;
  private size: number;

  constructor() {
    this.data = new Array(1);
    this.front = 0;
    this.size = 0;
  }

  get length(): number {
    return this.size;
  }

  isEmpty(): boolean {
    return this.size === 0;
  }

  pushFront(value: T): void {
    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    this.front = (this.front - 1 + this.data.length) % this.data.length;
    this.data[this.front] = value;
    this.size++;
  }

  pushBack(value: T): void {
    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    const backIndex = (this.front + this.size) % this.data.length;
    this.data[backIndex] = value;
    this.size++;
  }

  popFront(): T {
    if (this.isEmpty()) {
      throw new Error("Deque is empty");
    }

    const value = this.data[this.front] as T;
    this.data[this.front] = undefined;
    this.front = (this.front + 1) % this.data.length;
    this.size--;
    return value;
  }

  popBack(): T {
    if (this.isEmpty()) {
      throw new Error("Deque is empty");
    }

    const backIndex = (this.front + this.size - 1) % this.data.length;
    const value = this.data[backIndex] as T;
    this.data[backIndex] = undefined;
    this.size--;
    return value;
  }

  peekFront(): T {
    if (this.isEmpty()) {
      throw new Error("Deque is empty");
    }

    return this.data[this.front] as T;
  }

  peekBack(): T {
    if (this.isEmpty()) {
      throw new Error("Deque is empty");
    }

    const backIndex = (this.front + this.size - 1) % this.data.length;
    return this.data[backIndex] as T;
  }

  private resize(newCapacity: number): void {
    const newData = new Array<T | undefined>(newCapacity);

    for (let i = 0; i < this.size; i++) {
      const oldIndex = (this.front + i) % this.data.length;
      newData[i] = this.data[oldIndex];
    }

    this.data = newData;
    this.front = 0;
  }
}

const deque = new ArrayDeque<number>();
deque.pushBack(10);
deque.pushBack(20);
deque.pushFront(5);
deque.pushBack(30);

console.log(deque.popFront());  // 5
console.log(deque.popBack());   // 30
console.log(deque.peekFront()); // 10
console.log(deque.peekBack());  // 20
```

### 4.4 Java

```java
public class ArrayDequeManual<T> {
    private Object[] data;
    private int front;
    private int size;

    public ArrayDequeManual() {
        data = new Object[1];
        front = 0;
        size = 0;
    }

    public int size() {
        return size;
    }

    public boolean isEmpty() {
        return size == 0;
    }

    public void pushFront(T value) {
        if (size == data.length) {
            resize(data.length * 2);
        }

        front = (front - 1 + data.length) % data.length;
        data[front] = value;
        size++;
    }

    public void pushBack(T value) {
        if (size == data.length) {
            resize(data.length * 2);
        }

        int backIndex = (front + size) % data.length;
        data[backIndex] = value;
        size++;
    }

    @SuppressWarnings("unchecked")
    public T popFront() {
        if (isEmpty()) {
            throw new IllegalStateException("Deque is empty");
        }

        T value = (T) data[front];
        data[front] = null;
        front = (front + 1) % data.length;
        size--;
        return value;
    }

    @SuppressWarnings("unchecked")
    public T popBack() {
        if (isEmpty()) {
            throw new IllegalStateException("Deque is empty");
        }

        int backIndex = (front + size - 1) % data.length;
        T value = (T) data[backIndex];
        data[backIndex] = null;
        size--;
        return value;
    }

    @SuppressWarnings("unchecked")
    public T peekFront() {
        if (isEmpty()) {
            throw new IllegalStateException("Deque is empty");
        }

        return (T) data[front];
    }

    @SuppressWarnings("unchecked")
    public T peekBack() {
        if (isEmpty()) {
            throw new IllegalStateException("Deque is empty");
        }

        int backIndex = (front + size - 1) % data.length;
        return (T) data[backIndex];
    }

    private void resize(int newCapacity) {
        Object[] newData = new Object[newCapacity];

        for (int i = 0; i < size; i++) {
            int oldIndex = (front + i) % data.length;
            newData[i] = data[oldIndex];
        }

        data = newData;
        front = 0;
    }

    public static void main(String[] args) {
        ArrayDequeManual<Integer> deque = new ArrayDequeManual<>();

        deque.pushBack(10);
        deque.pushBack(20);
        deque.pushFront(5);
        deque.pushBack(30);

        System.out.println(deque.popFront());  // 5
        System.out.println(deque.popBack());   // 30
        System.out.println(deque.peekFront()); // 10
        System.out.println(deque.peekBack());  // 20
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <stdexcept>
using namespace std;

template <typename T>
class ArrayDeque {
private:
    T* data;
    int frontIndex;
    int sizeValue;
    int capacityValue;

    void resize(int newCapacity) {
        T* newData = new T[newCapacity];

        for (int i = 0; i < sizeValue; i++) {
            int oldIndex = (frontIndex + i) % capacityValue;
            newData[i] = data[oldIndex];
        }

        delete[] data;
        data = newData;
        capacityValue = newCapacity;
        frontIndex = 0;
    }

public:
    ArrayDeque() {
        capacityValue = 1;
        sizeValue = 0;
        frontIndex = 0;
        data = new T[capacityValue];
    }

    ArrayDeque(const ArrayDeque&) = delete;
    ArrayDeque& operator=(const ArrayDeque&) = delete;

    ~ArrayDeque() {
        delete[] data;
    }

    int size() const {
        return sizeValue;
    }

    bool isEmpty() const {
        return sizeValue == 0;
    }

    void pushFront(T value) {
        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        frontIndex = (frontIndex - 1 + capacityValue) % capacityValue;
        data[frontIndex] = value;
        sizeValue++;
    }

    void pushBack(T value) {
        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        int backIndex = (frontIndex + sizeValue) % capacityValue;
        data[backIndex] = value;
        sizeValue++;
    }

    T popFront() {
        if (isEmpty()) {
            throw runtime_error("Deque is empty");
        }

        T value = data[frontIndex];
        frontIndex = (frontIndex + 1) % capacityValue;
        sizeValue--;
        return value;
    }

    T popBack() {
        if (isEmpty()) {
            throw runtime_error("Deque is empty");
        }

        int backIndex = (frontIndex + sizeValue - 1) % capacityValue;
        T value = data[backIndex];
        sizeValue--;
        return value;
    }

    T peekFront() const {
        if (isEmpty()) {
            throw runtime_error("Deque is empty");
        }

        return data[frontIndex];
    }

    T peekBack() const {
        if (isEmpty()) {
            throw runtime_error("Deque is empty");
        }

        int backIndex = (frontIndex + sizeValue - 1) % capacityValue;
        return data[backIndex];
    }
};

int main() {
    ArrayDeque<int> deque;

    deque.pushBack(10);
    deque.pushBack(20);
    deque.pushFront(5);
    deque.pushBack(30);

    cout << deque.popFront() << endl;  // 5
    cout << deque.popBack() << endl;   // 30
    cout << deque.peekFront() << endl; // 10
    cout << deque.peekBack() << endl;  // 20

    return 0;
}
```

---

## 5. Cấu trúc có sẵn trong từng ngôn ngữ

### C#

C# có `Queue<T>` và `Stack<T>`, nhưng thư viện chuẩn thường không có `Deque<T>` riêng.

Có thể dùng `LinkedList<T>` để thao tác hai đầu:

```csharp
var deque = new LinkedList<int>();

deque.AddFirst(10); // push front
deque.AddLast(20);  // push back

int front = deque.First!.Value;
int back = deque.Last!.Value;

deque.RemoveFirst(); // pop front
deque.RemoveLast();  // pop back
```

Ghi nhớ:

- `LinkedList<T>` là Doubly Linked List.
- Thêm/xóa đầu/cuối là O(1).
- Truy cập theo index là O(n).
- Nếu cần hiệu năng kiểu circular array, có thể tự cài hoặc dùng thư viện ngoài.

### Python

```python
from collections import deque

dq = deque()

dq.appendleft(10) # push front
dq.append(20)     # push back

print(dq[0])      # peek front
print(dq[-1])     # peek back

dq.popleft()      # pop front
dq.pop()          # pop back
```

Ghi nhớ:

- `collections.deque` là lựa chọn chuẩn cho Deque.
- `append`, `appendleft`, `pop`, `popleft` đều O(1).
- Truy cập giữa deque không phải thế mạnh.

### TypeScript

TypeScript/JavaScript không có Deque chuẩn.

Với dữ liệu nhỏ, có thể dùng Array:

```typescript
const dq: number[] = [];

dq.unshift(10); // push front, O(n)
dq.push(20);    // push back, O(1)

console.log(dq[0]);             // peek front
console.log(dq[dq.length - 1]); // peek back

dq.shift(); // pop front, O(n)
dq.pop();   // pop back, O(1)
```

Ghi nhớ:

- `push`/`pop` ở cuối tốt.
- `unshift`/`shift` ở đầu thường O(n).
- Với dữ liệu lớn, nên tự cài circular deque hoặc dùng thư viện.

### Java

```java
import java.util.ArrayDeque;
import java.util.Deque;

Deque<Integer> dq = new ArrayDeque<>();

dq.addFirst(10); // push front
dq.addLast(20);  // push back

System.out.println(dq.peekFirst());
System.out.println(dq.peekLast());

dq.removeFirst(); // pop front
dq.removeLast();  // pop back
```

Ghi nhớ:

- `ArrayDeque` là lựa chọn chuẩn cho Deque.
- Có thể dùng nó làm Stack hoặc Queue.
- Không cho phép `null`.
- Thường nhanh hơn `LinkedList` cho stack/queue/deque thông thường.

### C++

```cpp
#include <deque>
#include <iostream>
using namespace std;

deque<int> dq;

dq.push_front(10);
dq.push_back(20);

cout << dq.front() << endl;
cout << dq.back() << endl;

dq.pop_front();
dq.pop_back();
```

Ghi nhớ:

- `std::deque<T>` là Deque chuẩn của C++.
- `push_front`, `push_back`, `pop_front`, `pop_back` thường O(1).
- Khác `std::vector`, deque thêm/xóa đầu tốt hơn.
- Khác linked list, deque vẫn hỗ trợ truy cập index O(1), nhưng bộ nhớ tổ chức theo nhiều block.

---

## 6. Khi nào sử dụng Deque?

Nên dùng Deque khi:

- Cần thêm/xóa ở cả đầu và cuối.
- Cần dùng một cấu trúc vừa giống Stack vừa giống Queue.
- Làm Sliding Window Maximum.
- Làm 0-1 BFS.
- Cần kiểm tra palindrome bằng hai đầu.
- Cần giữ ứng viên max/min trong cửa sổ trượt.
- Cần hàng đợi mà đôi khi task ưu tiên được đưa lên đầu.

Không nên dùng Deque khi:

- Chỉ cần Stack đơn giản.
- Chỉ cần Queue đơn giản.
- Cần tìm kiếm nhanh theo key.
- Cần sắp xếp dữ liệu.
- Cần truy cập giữa thường xuyên trong Python `deque` hoặc linked-list deque.

Quy tắc thực tế:

> Nếu bài toán cần thao tác ở cả hai đầu, hãy nghĩ đến Deque trước khi tự xoay xở bằng Array thường.

---

## 7. Độ phức tạp

### Deque dùng Circular Array

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| `pushFront` | O(1) khấu hao | Thỉnh thoảng resize O(n) |
| `pushBack` | O(1) khấu hao | Thỉnh thoảng resize O(n) |
| `popFront` | O(1) | Cập nhật `front` |
| `popBack` | O(1) | Tính `backIndex`, giảm size |
| `peekFront` | O(1) | Xem `data[front]` |
| `peekBack` | O(1) | Xem `data[backIndex]` |
| Tìm kiếm | O(n) | Phải duyệt |
| Bộ nhớ | O(n) | Lưu `n` phần tử |

### Deque dùng Doubly Linked List

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| Thêm đầu/cuối | O(1) | Cập nhật head/tail |
| Xóa đầu/cuối | O(1) | Cập nhật head/tail |
| Xem đầu/cuối | O(1) | Dùng head/tail |
| Truy cập index | O(n) | Phải duyệt node |
| Bộ nhớ | O(n) | Mỗi node có `prev` và `next` |

### So sánh với Stack và Queue

| Cấu trúc | Thêm đầu | Thêm cuối | Xóa đầu | Xóa cuối | Nguyên tắc |
| -------- | :------: | :-------: | :-----: | :------: | --------- |
| Stack | Không chính | O(1) | Không chính | O(1) | LIFO |
| Queue | Không chính | O(1) | O(1) | Không chính | FIFO |
| Deque | O(1) | O(1) | O(1) | O(1) | Hai đầu |

---

## 8. Ứng dụng kinh điển: Sliding Window Maximum

Bài toán:

> Cho mảng `nums` và số `k`, tìm giá trị lớn nhất trong mỗi cửa sổ liên tiếp độ dài `k`.

Ví dụ:

```text
nums = [1, 3, -1, -3, 5, 3, 6, 7]
k = 3

Các cửa sổ:
[1, 3, -1] -> 3
[3, -1, -3] -> 3
[-1, -3, 5] -> 5
[-3, 5, 3] -> 5
[5, 3, 6] -> 6
[3, 6, 7] -> 7

Kết quả: [3, 3, 5, 5, 6, 7]
```

Ý tưởng dùng Deque:

- Deque lưu **index**, không lưu giá trị trực tiếp.
- Các index trong deque luôn có giá trị giảm dần.
- Đầu deque luôn là index của phần tử lớn nhất trong cửa sổ hiện tại.
- Khi index ở đầu đã ra khỏi cửa sổ, pop front.
- Khi giá trị mới lớn hơn hoặc bằng giá trị ở cuối deque, pop back.

### Mô phỏng nhanh

```text
nums = [1, 3, -1]
k = 3

i = 0, value = 1
deque = [0]          -> values [1]

i = 1, value = 3
3 >= 1, pop back 0
deque = [1]          -> values [3]

i = 2, value = -1
-1 < 3, push back 2
deque = [1, 2]       -> values [3, -1]

max = nums[deque[0]] = nums[1] = 3
```

### Code Python

```python
from collections import deque


def max_sliding_window(nums: list[int], k: int) -> list[int]:
    dq = deque()
    result = []

    for i, value in enumerate(nums):
        while dq and dq[0] <= i - k:
            dq.popleft()

        while dq and nums[dq[-1]] <= value:
            dq.pop()

        dq.append(i)

        if i >= k - 1:
            result.append(nums[dq[0]])

    return result


print(max_sliding_window([1, 3, -1, -3, 5, 3, 6, 7], 3))
```

### Code TypeScript

```typescript
function maxSlidingWindow(nums: number[], k: number): number[] {
  const deque: number[] = [];
  let head = 0;
  const result: number[] = [];

  for (let i = 0; i < nums.length; i++) {
    while (head < deque.length && deque[head] <= i - k) {
      head++;
    }

    while (head < deque.length && nums[deque[deque.length - 1]] <= nums[i]) {
      deque.pop();
    }

    deque.push(i);

    if (i >= k - 1) {
      result.push(nums[deque[head]]);
    }
  }

  return result;
}
```

Độ phức tạp:

| Thành phần | Độ phức tạp |
| ---------- | :---------: |
| Thời gian | O(n) |
| Bộ nhớ | O(k) |

Mỗi index được thêm vào deque một lần và bị xóa khỏi deque nhiều nhất một lần.

---

## 9. Ứng dụng kinh điển: 0-1 BFS

**0-1 BFS** dùng cho graph có trọng số cạnh chỉ là `0` hoặc `1`.

Ý tưởng:

- Nếu đi qua cạnh trọng số `0`, đưa node mới vào **đầu deque**.
- Nếu đi qua cạnh trọng số `1`, đưa node mới vào **cuối deque**.

Nhờ vậy node có khoảng cách nhỏ hơn được xử lý sớm hơn.

```text
edge weight 0 -> pushFront
edge weight 1 -> pushBack
```

So với Dijkstra dùng priority queue, 0-1 BFS đơn giản và nhanh hơn trong trường hợp trọng số chỉ có `0` và `1`.

Độ phức tạp:

```text
O(V + E)
```

---

## 10. Pattern quan trọng với Deque

### 10.1 Monotonic Deque

Deque giữ các phần tử theo thứ tự tăng hoặc giảm.

Ứng dụng:

- Sliding Window Maximum.
- Sliding Window Minimum.
- Shortest Subarray with Sum at Least K.

### 10.2 Two-Ended Simulation

Khi cần thao tác cả hai đầu:

```text
push front
push back
pop front
pop back
```

Ứng dụng:

- Browser history.
- Card game.
- Undo/redo biến thể.

### 10.3 Palindrome Checking

Đưa các ký tự vào deque:

```text
while size > 1:
    if popFront() != popBack():
        not palindrome
```

### 10.4 0-1 BFS

Deque thay priority queue khi trọng số chỉ là `0` hoặc `1`.

```text
weight 0 -> pushFront
weight 1 -> pushBack
```

---

## 11. Lỗi thường gặp

### 11.1 Nhầm `Deque` với `dequeue`

```text
Deque   = Double-Ended Queue, một cấu trúc dữ liệu.
dequeue = thao tác lấy phần tử đầu của Queue.
```

Hai từ này gần giống nhau nhưng không cùng nghĩa.

### 11.2 Dùng `shift()` / `unshift()` trong TypeScript cho dữ liệu lớn

Sai nếu cần hiệu năng tốt:

```typescript
arr.shift();
arr.unshift(10);
```

Vì có thể phải dịch nhiều phần tử, thường O(n).

Với dữ liệu lớn, nên dùng circular deque hoặc thư viện deque.

### 11.3 Quên xử lý index âm

Sai:

```text
front = (front - 1) % capacity
```

Trong nhiều ngôn ngữ, `%` với số âm vẫn có thể ra số âm.

Đúng:

```text
front = (front - 1 + capacity) % capacity
```

### 11.4 Resize circular deque sai

Nếu `front` không ở `0`, không copy trực tiếp:

```text
newData[i] = oldData[i]
```

Đúng:

```text
oldIndex = (front + i) % oldCapacity
newData[i] = oldData[oldIndex]
```

Sau resize:

```text
front = 0
```

### 11.5 Pop khi rỗng

Trước khi `popFront` hoặc `popBack`, cần kiểm tra:

```text
size > 0
```

Nếu rỗng, nên báo lỗi hoặc trả về giá trị đặc biệt tùy thiết kế.

### 11.6 Sliding Window lưu value thay vì index

Trong Sliding Window Maximum, nên lưu **index**.

Nếu chỉ lưu value, bạn khó biết phần tử đó đã ra khỏi cửa sổ hay chưa.

---

## 12. So sánh Deque với cấu trúc khác

| Cấu trúc | Thêm đầu | Thêm cuối | Xóa đầu | Xóa cuối | Truy cập giữa | Ứng dụng |
| -------- | :------: | :-------: | :-----: | :------: | :-----------: | -------- |
| Stack | Không chính | O(1) | Không chính | O(1) | Không | DFS, undo |
| Queue | Không chính | O(1) | O(1) | Không chính | Không | BFS |
| Deque | O(1) | O(1) | O(1) | O(1) | Tùy cài đặt | Sliding window, 0-1 BFS |
| Priority Queue | Không theo đầu/cuối | O(log n) | O(log n) | Không | Không | Dijkstra, Top K |
| Linked List | O(1) nếu có head | O(1) nếu có tail | O(1) | O(1) nếu doubly | O(n) | Đổi liên kết |
| Dynamic Array | O(n) đầu | O(1) cuối | O(n) đầu | O(1) cuối | O(1) | Random access |

---

## 13. Bài tập tự luyện

1. Tự triển khai Deque bằng Circular Array.
2. Tự triển khai Deque bằng Doubly Linked List.
3. Viết hàm kiểm tra palindrome bằng Deque.
4. Làm bài Sliding Window Maximum.
5. Làm bài Sliding Window Minimum.
6. Viết 0-1 BFS cho graph có cạnh trọng số `0` và `1`.
7. Mô phỏng browser history bằng Deque.
8. So sánh Queue, Stack và Deque bằng ví dụ thực tế.
9. Giải thích vì sao `pushFront` cần `(front - 1 + capacity) % capacity`.
10. Giải thích vì sao Sliding Window Maximum dùng index thay vì value.

---

## 14. Tóm tắt

Deque là **Double-Ended Queue**:

- Cho phép thêm/xóa ở cả đầu và cuối.
- Có thể dùng như Stack hoặc Queue.
- Các thao tác hai đầu thường là `O(1)`.
- Có thể cài bằng Circular Array hoặc Doubly Linked List.
- Rất hữu ích trong Sliding Window Maximum, 0-1 BFS, palindrome checking và các mô phỏng hai đầu.
- Cần phân biệt **Deque** với thao tác **dequeue**.

Nếu Queue là "vào cuối, ra đầu", thì Deque là phiên bản linh hoạt hơn: cả hai đầu đều có thể thêm và xóa.
