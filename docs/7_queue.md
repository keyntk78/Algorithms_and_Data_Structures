# Queue Guide

Bài viết này giải thích **Queue** từ khái niệm, nguyên lý hoạt động, mô phỏng trực quan, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các cấu trúc/hàm có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

> Bài trước: [6_stack.md](6_stack.md)
>
> Nền tảng liên quan: [1_array.md](1_array.md), [2_linked_list.md](2_linked_list.md)

---

## 1. Khái niệm

**Queue** là cấu trúc dữ liệu hoạt động theo nguyên tắc:

> **FIFO** - First In, First Out: phần tử vào trước sẽ được lấy ra trước.

Hãy tưởng tượng hàng người chờ mua vé:

- Người đến trước đứng đầu hàng.
- Người đến sau đứng cuối hàng.
- Khi phục vụ, người ở đầu hàng được xử lý trước.

```text
front                         rear
  |                            |
  v                            v
[10] -> [20] -> [30] -> [40]

dequeue() lấy 10
enqueue(50) thêm 50 vào cuối
```

### Các thao tác chính

| Thao tác | Ý nghĩa |
| -------- | ------- |
| `enqueue(x)` | Thêm `x` vào cuối queue |
| `dequeue()` | Lấy và xóa phần tử ở đầu queue |
| `peek()` / `front()` | Xem phần tử đầu queue nhưng không xóa |
| `isEmpty()` | Kiểm tra queue có rỗng không |
| `size()` | Lấy số phần tử hiện có |

Ví dụ:

```text
enqueue(10) -> [10]
enqueue(20) -> [10, 20]
enqueue(30) -> [10, 20, 30]
dequeue()   -> lấy 10, còn [20, 30]
peek()      -> xem 20, queue vẫn [20, 30]
```

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Nguyên tắc | FIFO |
| Thêm phần tử | Ở cuối queue |
| Lấy phần tử | Ở đầu queue |
| Truy cập phần tử giữa | Không trực tiếp |
| Cài đặt phổ biến | Circular Array hoặc Linked List |
| Dùng nhiều trong thuật toán | BFS, level order traversal, scheduling |

---

## 2. Nguyên lý hoạt động

Queue có hai đầu quan trọng:

- `front`: vị trí phần tử sẽ được lấy ra tiếp theo.
- `rear`: vị trí để thêm phần tử mới, hoặc vị trí ngay sau phần tử cuối tùy cách cài đặt.

### 2.1 Enqueue

Thêm phần tử vào cuối queue:

```text
Trước:
front
 |
 v
[10, 20, 30]
          ^
         rear

enqueue(40)

Sau:
front
 |
 v
[10, 20, 30, 40]
              ^
             rear
```

Nếu dùng linked list có `tail`, enqueue là **O(1)**.

Nếu dùng dynamic array đúng cách, enqueue cũng là **O(1)** khấu hao.

### 2.2 Dequeue

Lấy phần tử ở đầu queue:

```text
Trước:
front
 |
 v
[10, 20, 30, 40]

dequeue() lấy 10

Sau:
front
 |
 v
[20, 30, 40]
```

Quan trọng: nếu dùng mảng, không nên xóa đầu bằng cách dịch toàn bộ phần tử sang trái mỗi lần. Cách đó làm `dequeue` tốn **O(n)**.

Để `dequeue` là **O(1)**, ta dùng:

- Linked List: cập nhật `head`.
- Circular Array: tăng chỉ số `front`.

### 2.3 Peek / Front

Chỉ xem phần tử đầu queue, không xóa:

```text
queue = [20, 30, 40]
peek() = 20
queue vẫn là [20, 30, 40]
```

`peek` là **O(1)**.

### 2.4 Queue rỗng

Queue rỗng khi:

```text
size == 0
```

Không được `dequeue` hoặc `peek` khi queue rỗng.

---

## 3. Circular Queue

Nếu cài Queue bằng mảng thường, xóa đầu bằng cách dịch phần tử là chậm:

```text
[10, 20, 30, 40]
dequeue 10
[20, 30, 40, _]  <- phải dịch 20, 30, 40 sang trái
```

**Circular Queue** giải quyết bằng cách xem mảng như một vòng tròn.

Ta lưu:

- `data`: mảng chứa phần tử.
- `front`: index của phần tử đầu.
- `size`: số phần tử hiện có.
- `capacity`: độ dài mảng.

Vị trí thật của phần tử logic thứ `i` là:

```text
realIndex = (front + i) % capacity
```

### Ví dụ circular array

```text
capacity = 5
data     = [_, 20, 30, 40, _]
front    = 1
size     = 3

Queue logic:
[20, 30, 40]
```

Thêm `50`:

```text
rearIndex = (front + size) % capacity
          = (1 + 3) % 5
          = 4

data = [_, 20, 30, 40, 50]
size = 4
```

Thêm `60` tiếp:

```text
rearIndex = (1 + 4) % 5 = 0

data = [60, 20, 30, 40, 50]
size = 5

Queue logic:
[20, 30, 40, 50, 60]
```

Index quay vòng nhờ phép `%`.

---

## 4. Mô phỏng

### 4.1 Sơ đồ hoạt động

```mermaid
flowchart TD
    A["Bắt đầu"] --> B{"Thao tác là gì?"}
    B -- "enqueue(x)" --> C{"Queue đầy chưa?"}
    C -- "Có" --> D["Resize capacity"]
    C -- "Không" --> E["Tính rearIndex"]
    D --> E
    E --> F["Gán x vào rearIndex"]
    F --> G["size tăng 1"]
    B -- "dequeue()" --> H{"Queue rỗng?"}
    H -- "Có" --> I["Báo lỗi underflow"]
    H -- "Không" --> J["Lấy data[front]"]
    J --> K["front = (front + 1) % capacity"]
    K --> L["size giảm 1"]
    B -- "peek()" --> M{"Queue rỗng?"}
    M -- "Có" --> N["Báo lỗi"]
    M -- "Không" --> O["Trả về data[front]"]
    G --> P["Hoàn tất"]
    I --> P
    L --> P
    N --> P
    O --> P
```

### 4.2 Mô phỏng thao tác

Thực hiện:

```text
enqueue(10)
enqueue(20)
enqueue(30)
dequeue()
enqueue(40)
peek()
dequeue()
```

| Bước | Thao tác | Queue logic | Front |
| ---- | -------- | ----------- | ----- |
| 1 | `enqueue(10)` | `[10]` | `10` |
| 2 | `enqueue(20)` | `[10, 20]` | `10` |
| 3 | `enqueue(30)` | `[10, 20, 30]` | `10` |
| 4 | `dequeue()` | `[20, 30]` | `20` |
| 5 | `enqueue(40)` | `[20, 30, 40]` | `20` |
| 6 | `peek()` | `[20, 30, 40]` | `20` |
| 7 | `dequeue()` | `[30, 40]` | `30` |

### 4.3 Hình dung theo hàng ngang

```text
Sau enqueue(10), enqueue(20), enqueue(30):

front             rear
  |                |
  v                v
[10] -> [20] -> [30]
```

Sau `dequeue()`:

```text
front      rear
  |         |
  v         v
[20] -> [30]
```

Sau `enqueue(40)`:

```text
front             rear
  |                |
  v                v
[20] -> [30] -> [40]
```

### 4.4 Mô phỏng circular wrap-around

```text
capacity = 5
data = [10, 20, 30, 40, _]
front = 0
size = 4
```

Dequeue hai lần:

```text
dequeue() lấy 10
front = 1

dequeue() lấy 20
front = 2

data = [10, 20, 30, 40, _]
queue logic = [30, 40]
```

Enqueue `50`, `60`, `70`:

```text
enqueue(50) -> index (2 + 2) % 5 = 4
data = [10, 20, 30, 40, 50]

enqueue(60) -> index (2 + 3) % 5 = 0
data = [60, 20, 30, 40, 50]

enqueue(70) -> index (2 + 4) % 5 = 1
data = [60, 70, 30, 40, 50]

queue logic = [30, 40, 50, 60, 70]
```

---

## 5. Cách triển khai thủ công

Các phiên bản dưới đây tự triển khai queue bằng **circular dynamic array**.

Các thao tác có:

- `Enqueue`
- `Dequeue`
- `Peek`
- `IsEmpty`
- `Count`

### 5.1 C#

```csharp
using System;

public class ArrayQueue<T>
{
    private T[] data;
    private int front;
    private int size;

    public ArrayQueue()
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

    public void Enqueue(T value)
    {
        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        int rearIndex = (front + size) % data.Length;
        data[rearIndex] = value;
        size++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T value = data[front];
        data[front] = default!;
        front = (front + 1) % data.Length;
        size--;
        return value;
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        return data[front];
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
        var queue = new ArrayQueue<int>();

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Console.WriteLine(queue.Peek());    // 10
        Console.WriteLine(queue.Dequeue()); // 10
        Console.WriteLine(queue.Dequeue()); // 20
    }
}
```

### 5.2 Python

```python
class ArrayQueue:
    def __init__(self):
        self._data = [None]
        self._front = 0
        self._size = 0

    def __len__(self):
        return self._size

    def is_empty(self):
        return self._size == 0

    def enqueue(self, value):
        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        rear_index = (self._front + self._size) % len(self._data)
        self._data[rear_index] = value
        self._size += 1

    def dequeue(self):
        if self.is_empty():
            raise IndexError("queue is empty")

        value = self._data[self._front]
        self._data[self._front] = None
        self._front = (self._front + 1) % len(self._data)
        self._size -= 1
        return value

    def peek(self):
        if self.is_empty():
            raise IndexError("queue is empty")

        return self._data[self._front]

    def _resize(self, new_capacity):
        new_data = [None] * new_capacity

        for i in range(self._size):
            old_index = (self._front + i) % len(self._data)
            new_data[i] = self._data[old_index]

        self._data = new_data
        self._front = 0


queue = ArrayQueue()
queue.enqueue(10)
queue.enqueue(20)
queue.enqueue(30)

print(queue.peek())     # 10
print(queue.dequeue())  # 10
print(queue.dequeue())  # 20
```

### 5.3 TypeScript

```typescript
class ArrayQueue<T> {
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

  enqueue(value: T): void {
    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    const rearIndex = (this.front + this.size) % this.data.length;
    this.data[rearIndex] = value;
    this.size++;
  }

  dequeue(): T {
    if (this.isEmpty()) {
      throw new Error("Queue is empty");
    }

    const value = this.data[this.front] as T;
    this.data[this.front] = undefined;
    this.front = (this.front + 1) % this.data.length;
    this.size--;
    return value;
  }

  peek(): T {
    if (this.isEmpty()) {
      throw new Error("Queue is empty");
    }

    return this.data[this.front] as T;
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

const queue = new ArrayQueue<number>();
queue.enqueue(10);
queue.enqueue(20);
queue.enqueue(30);

console.log(queue.peek());    // 10
console.log(queue.dequeue()); // 10
console.log(queue.dequeue()); // 20
```

### 5.4 Java

```java
public class ArrayQueue<T> {
    private Object[] data;
    private int front;
    private int size;

    public ArrayQueue() {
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

    public void enqueue(T value) {
        if (size == data.length) {
            resize(data.length * 2);
        }

        int rearIndex = (front + size) % data.length;
        data[rearIndex] = value;
        size++;
    }

    @SuppressWarnings("unchecked")
    public T dequeue() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }

        T value = (T) data[front];
        data[front] = null;
        front = (front + 1) % data.length;
        size--;
        return value;
    }

    @SuppressWarnings("unchecked")
    public T peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Queue is empty");
        }

        return (T) data[front];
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
        ArrayQueue<Integer> queue = new ArrayQueue<>();

        queue.enqueue(10);
        queue.enqueue(20);
        queue.enqueue(30);

        System.out.println(queue.peek());    // 10
        System.out.println(queue.dequeue()); // 10
        System.out.println(queue.dequeue()); // 20
    }
}
```

### 5.5 C++

```cpp
#include <iostream>
#include <stdexcept>
using namespace std;

template <typename T>
class ArrayQueue {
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
    ArrayQueue() {
        capacityValue = 1;
        sizeValue = 0;
        frontIndex = 0;
        data = new T[capacityValue];
    }

    ArrayQueue(const ArrayQueue&) = delete;
    ArrayQueue& operator=(const ArrayQueue&) = delete;

    ~ArrayQueue() {
        delete[] data;
    }

    int size() const {
        return sizeValue;
    }

    bool isEmpty() const {
        return sizeValue == 0;
    }

    void enqueue(T value) {
        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        int rearIndex = (frontIndex + sizeValue) % capacityValue;
        data[rearIndex] = value;
        sizeValue++;
    }

    T dequeue() {
        if (isEmpty()) {
            throw runtime_error("Queue is empty");
        }

        T value = data[frontIndex];
        frontIndex = (frontIndex + 1) % capacityValue;
        sizeValue--;
        return value;
    }

    T peek() const {
        if (isEmpty()) {
            throw runtime_error("Queue is empty");
        }

        return data[frontIndex];
    }
};

int main() {
    ArrayQueue<int> queue;

    queue.enqueue(10);
    queue.enqueue(20);
    queue.enqueue(30);

    cout << queue.peek() << endl;    // 10
    cout << queue.dequeue() << endl; // 10
    cout << queue.dequeue() << endl; // 20

    return 0;
}
```

---

## 6. Cấu trúc có sẵn trong từng ngôn ngữ

Khi làm thực tế, nên dùng cấu trúc có sẵn thay vì tự viết queue.

### C#

```csharp
var queue = new Queue<int>();

queue.Enqueue(10);
queue.Enqueue(20);
queue.Enqueue(30);

Console.WriteLine(queue.Peek());    // 10
Console.WriteLine(queue.Dequeue()); // 10
```

Ghi nhớ:

- `Queue<T>` nằm trong `System.Collections.Generic`.
- `Enqueue`, `Dequeue`, `Peek` thường O(1).
- `Dequeue` hoặc `Peek` khi rỗng sẽ ném exception.

### Python

```python
from collections import deque

queue = deque()

queue.append(10)    # enqueue
queue.append(20)
queue.append(30)

print(queue[0])        # peek -> 10
print(queue.popleft()) # dequeue -> 10
```

Ghi nhớ:

- Dùng `collections.deque` cho queue.
- `append` thêm cuối O(1).
- `popleft` lấy đầu O(1).
- Không dùng `list.pop(0)` cho queue vì tốn O(n).

### TypeScript

```typescript
class SimpleQueue<T> {
  private data: T[] = [];
  private head = 0;

  enqueue(value: T): void {
    this.data.push(value);
  }

  dequeue(): T | undefined {
    if (this.head >= this.data.length) {
      return undefined;
    }

    const value = this.data[this.head];
    this.head++;
    return value;
  }

  peek(): T | undefined {
    return this.data[this.head];
  }
}
```

Ghi nhớ:

- JavaScript/TypeScript không có Queue chuẩn.
- Không nên dùng `array.shift()` cho queue lớn vì thường O(n).
- Có thể dùng array + `head index` như ví dụ trên.

### Java

```java
import java.util.ArrayDeque;
import java.util.Queue;

Queue<Integer> queue = new ArrayDeque<>();

queue.add(10);
queue.add(20);
queue.add(30);

System.out.println(queue.peek()); // 10
System.out.println(queue.poll()); // 10
```

Ghi nhớ:

- Nên dùng `ArrayDeque` cho queue thông thường.
- `offer`/`poll`/`peek` thường an toàn hơn `add`/`remove`/`element`.
- `poll()` trả về `null` nếu queue rỗng.
- `remove()` ném exception nếu queue rỗng.

### C++

```cpp
#include <queue>
#include <iostream>
using namespace std;

queue<int> q;

q.push(10);
q.push(20);
q.push(30);

cout << q.front() << endl; // 10
q.pop();                   // pop không trả về giá trị
cout << q.front() << endl; // 20
```

Ghi nhớ:

- `std::queue<T>` là container adapter.
- `push()` để enqueue.
- `front()` để xem đầu queue.
- `pop()` chỉ xóa, không trả về giá trị.
- Có thể dùng `std::deque<T>` trực tiếp nếu cần thao tác ở cả hai đầu.

---

## 7. Khi nào sử dụng Queue?

Nên dùng Queue khi bài toán có tính chất:

- Cần xử lý theo thứ tự đến trước xử lý trước.
- Cần mô phỏng hàng đợi.
- Cần BFS trên graph/tree.
- Cần level order traversal trong cây.
- Cần scheduling task.
- Cần xử lý message/event theo thứ tự.
- Cần buffer dữ liệu dạng stream.

Không nên dùng Queue khi:

- Cần xử lý phần tử mới nhất trước, lúc đó dùng Stack.
- Cần tìm kiếm nhanh theo key, lúc đó dùng Hash Table.
- Cần truy cập phần tử ở giữa thường xuyên.
- Cần sort hoặc binary search trực tiếp.

Quy tắc thực tế:

> Nếu bài toán có câu chuyện "ai đến trước xử lý trước" hoặc "lan rộng từng lớp", hãy nghĩ đến Queue.

---

## 8. Độ phức tạp

### Queue dùng Circular Array

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| `enqueue` | O(1) khấu hao | Thường O(1), thỉnh thoảng resize O(n) |
| `dequeue` | O(1) | Tăng `front`, không dịch mảng |
| `peek` / `front` | O(1) | Xem `data[front]` |
| `isEmpty` | O(1) | Kiểm tra `size == 0` |
| `size` | O(1) | Nếu có biến lưu size |
| Tìm kiếm | O(n) | Phải duyệt |
| Bộ nhớ | O(n) | Lưu `n` phần tử |

### Queue dùng Linked List

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| `enqueue` cuối | O(1) | Cập nhật `tail.next` và `tail` |
| `dequeue` đầu | O(1) | Cập nhật `head` |
| `peek` | O(1) | Xem `head` |
| Bộ nhớ | O(n) | Mỗi node tốn thêm con trỏ |

### So sánh cách cài đặt

| Cài đặt | Ưu điểm | Nhược điểm |
| ------- | ------- | ---------- |
| Circular Array | Cache tốt, ít overhead, rất phổ biến | Cần xử lý wrap-around và resize |
| Linked List | Enqueue/dequeue O(1) ổn định, không resize | Tốn thêm bộ nhớ node, cache kém hơn |
| Array + `shift()` | Dễ viết | Dequeue O(n), không nên dùng cho dữ liệu lớn |

---

## 9. Ứng dụng kinh điển: BFS

**BFS** - Breadth-First Search - là thuật toán duyệt theo từng lớp.

Queue rất phù hợp vì BFS cần xử lý node được phát hiện trước trước.

### Ví dụ graph

```text
A -- B -- D
|    |
C -- E
```

Danh sách kề:

```text
A: B, C
B: A, D, E
C: A, E
D: B
E: B, C
```

BFS từ `A`:

```text
queue = [A]
visit A -> thêm B, C
queue = [B, C]
visit B -> thêm D, E
queue = [C, D, E]
visit C -> không thêm gì mới
queue = [D, E]
visit D
queue = [E]
visit E
queue = []
```

Thứ tự duyệt:

```text
A, B, C, D, E
```

### Code C#

```csharp
using System;
using System.Collections.Generic;

static List<string> Bfs(Dictionary<string, List<string>> graph, string start)
{
    var result = new List<string>();
    var visited = new HashSet<string>();
    var queue = new Queue<string>();

    visited.Add(start);
    queue.Enqueue(start);

    while (queue.Count > 0)
    {
        string node = queue.Dequeue();
        result.Add(node);

        foreach (string next in graph[node])
        {
            if (!visited.Contains(next))
            {
                visited.Add(next);
                queue.Enqueue(next);
            }
        }
    }

    return result;
}
```

### Code Python

```python
from collections import deque


def bfs(graph: dict[str, list[str]], start: str) -> list[str]:
    result = []
    visited = {start}
    queue = deque([start])

    while queue:
        node = queue.popleft()
        result.append(node)

        for next_node in graph[node]:
            if next_node not in visited:
                visited.add(next_node)
                queue.append(next_node)

    return result
```

### Code TypeScript

```typescript
function bfs(graph: Map<string, string[]>, start: string): string[] {
  const result: string[] = [];
  const visited = new Set<string>([start]);
  const queue: string[] = [start];
  let head = 0;

  while (head < queue.length) {
    const node = queue[head];
    head++;
    result.push(node);

    for (const next of graph.get(node) ?? []) {
      if (!visited.has(next)) {
        visited.add(next);
        queue.push(next);
      }
    }
  }

  return result;
}
```

### Code Java

```java
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Queue;
import java.util.Set;

static List<String> bfs(Map<String, List<String>> graph, String start) {
    List<String> result = new ArrayList<>();
    Set<String> visited = new HashSet<>();
    Queue<String> queue = new ArrayDeque<>();

    visited.add(start);
    queue.add(start);

    while (!queue.isEmpty()) {
        String node = queue.poll();
        result.add(node);

        for (String next : graph.get(node)) {
            if (!visited.contains(next)) {
                visited.add(next);
                queue.add(next);
            }
        }
    }

    return result;
}
```

### Code C++

```cpp
#include <queue>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

vector<string> bfs(
    unordered_map<string, vector<string>>& graph,
    const string& start
) {
    vector<string> result;
    unordered_set<string> visited;
    queue<string> q;

    visited.insert(start);
    q.push(start);

    while (!q.empty()) {
        string node = q.front();
        q.pop();
        result.push_back(node);

        for (const string& next : graph[node]) {
            if (!visited.count(next)) {
                visited.insert(next);
                q.push(next);
            }
        }
    }

    return result;
}
```

Độ phức tạp BFS:

| Thành phần | Độ phức tạp |
| ---------- | :---------: |
| Thời gian | O(V + E) |
| Bộ nhớ | O(V) |

Trong đó:

- `V` là số đỉnh.
- `E` là số cạnh.

---

## 10. Các biến thể liên quan

### 10.1 Deque

**Deque** - Double-Ended Queue - cho phép thêm/xóa ở cả hai đầu.

```text
push_front
push_back
pop_front
pop_back
```

Ứng dụng:

- Sliding Window Maximum.
- Palindrome checking.
- 0-1 BFS.

### 10.2 Priority Queue

**Priority Queue** không lấy phần tử theo thứ tự vào trước, mà lấy phần tử có độ ưu tiên cao nhất.

Ví dụ:

```text
enqueue(task, priority)
dequeue() lấy task có priority cao nhất
```

Priority Queue thường được cài bằng Heap.

Ứng dụng:

- Dijkstra.
- Top K.
- Scheduling theo độ ưu tiên.

### 10.3 Circular Queue cố định

Circular Queue có thể dùng capacity cố định, không resize.

Ứng dụng:

- Buffer âm thanh/video.
- Ring buffer.
- Hệ thống nhúng.
- Streaming data.

Nếu queue đầy, có thể:

- Báo lỗi.
- Ghi đè phần tử cũ nhất.
- Chặn producer đợi consumer.

---

## 11. Pattern quan trọng với Queue

### 11.1 BFS trên graph

Queue giữ các node đang chờ xử lý:

```text
enqueue start

while queue not empty:
    node = dequeue
    enqueue các neighbor chưa thăm
```

### 11.2 Level Order Traversal

Duyệt cây theo từng tầng:

```text
        1
       / \
      2   3
     / \
    4   5

Level order: 1, 2, 3, 4, 5
```

Queue giúp xử lý hết tầng hiện tại rồi mới sang tầng tiếp theo.

### 11.3 Multi-source BFS

Thay vì chỉ enqueue một điểm bắt đầu, enqueue nhiều nguồn cùng lúc.

Ứng dụng:

- Rotting Oranges.
- Map khoảng cách đến nguồn gần nhất.
- Lan truyền trong grid.

### 11.4 Sliding Window với Deque

Deque có thể giữ các index ứng viên để tìm max/min trong cửa sổ trượt.

Ứng dụng:

- Sliding Window Maximum.
- Shortest Subarray with Sum at Least K.

### 11.5 Producer - Consumer

Queue làm vùng đệm giữa bên tạo dữ liệu và bên xử lý dữ liệu:

```text
producer -> queue -> consumer
```

Ứng dụng:

- Task queue.
- Message queue.
- Event loop.

---

## 12. Lỗi thường gặp

### 12.1 Dùng `list.pop(0)` trong Python

Sai nếu queue lớn:

```python
queue = []
queue.pop(0)
```

Vì xóa đầu list làm các phần tử còn lại bị dịch, tốn O(n).

Đúng:

```python
from collections import deque

queue = deque()
queue.popleft()
```

### 12.2 Dùng `shift()` trong TypeScript cho queue lớn

Sai:

```typescript
queue.shift();
```

`shift()` thường làm dịch phần tử, có thể O(n).

Đúng hơn:

```typescript
let head = 0;
const queue: number[] = [];

queue.push(10);
const value = queue[head];
head++;
```

### 12.3 Nhầm Queue với Stack

Queue:

```text
First In, First Out
```

Stack:

```text
Last In, First Out
```

BFS thường dùng Queue. DFS thường dùng Stack hoặc recursion.

### 12.4 Dequeue khi queue rỗng

Sai:

```text
value = dequeue()
```

khi chưa kiểm tra queue có rỗng không.

Đúng:

```text
if queue is not empty:
    value = dequeue()
```

### 12.5 Sai công thức circular index

Với circular queue:

```text
rearIndex = (front + size) % capacity
```

Sau dequeue:

```text
front = (front + 1) % capacity
```

Quên `% capacity` sẽ làm index vượt khỏi mảng.

### 12.6 Resize circular queue sai thứ tự

Khi resize, không được copy thẳng từ index `0` nếu `front` không phải `0`.

Sai:

```text
newData[i] = oldData[i]
```

Đúng:

```text
oldIndex = (front + i) % oldCapacity
newData[i] = oldData[oldIndex]
```

Sau resize nên đặt:

```text
front = 0
```

### 12.7 Nhầm `std::queue::pop()` trong C++

Trong C++, `pop()` không trả về giá trị.

Sai:

```cpp
int x = q.pop();
```

Đúng:

```cpp
int x = q.front();
q.pop();
```

---

## 13. So sánh Queue với cấu trúc khác

| Cấu trúc | Nguyên tắc | Thêm | Xóa | Truy cập giữa | Ứng dụng |
| -------- | ---------- | :--: | :--: | :-----------: | -------- |
| Queue | FIFO | O(1) | O(1) | Không | BFS, scheduling, buffer |
| Stack | LIFO | O(1) | O(1) | Không | DFS, undo, ngoặc |
| Deque | Hai đầu | O(1) | O(1) | Không | Sliding window, 0-1 BFS |
| Priority Queue | Theo priority | O(log n) | O(log n) | Không | Dijkstra, Top K |
| Array | Theo index | O(1) cuối | O(1) cuối | O(1) | Random access |
| Linked List | Theo liên kết | O(1) đầu/cuối nếu có head/tail | O(1) đầu | O(n) | Đổi liên kết |

---

## 14. Bài tập tự luyện

1. Tự triển khai Queue bằng Circular Array.
2. Tự triển khai Queue bằng Linked List.
3. Viết hàm đảo ngược Queue bằng Stack.
4. Viết BFS trên graph dùng Queue.
5. Viết level order traversal cho binary tree.
6. Viết hàm đếm số bước ngắn nhất trong grid bằng BFS.
7. Làm bài Rotting Oranges bằng multi-source BFS.
8. Tự triển khai Circular Queue capacity cố định.
9. So sánh `deque.popleft()` với `list.pop(0)` trong Python.
10. Giải thích vì sao Queue phù hợp với BFS hơn Stack.
11. Viết Sliding Window Maximum bằng Deque.
12. Giải thích sự khác nhau giữa Queue, Deque và Priority Queue.

---

## 15. Tóm tắt

Queue là cấu trúc dữ liệu hoạt động theo nguyên tắc **FIFO**:

- Phần tử vào trước được lấy ra trước.
- `enqueue` thêm vào cuối queue.
- `dequeue` lấy và xóa phần tử đầu queue.
- `peek/front` xem phần tử đầu nhưng không xóa.
- `enqueue`, `dequeue`, `peek` thường là `O(1)`.
- Có thể cài bằng Circular Array hoặc Linked List.
- Không nên cài queue bằng cách xóa đầu mảng rồi dịch phần tử.
- Queue là cấu trúc cốt lõi của BFS, level order traversal, scheduling và buffer.

Nắm chắc Queue sẽ giúp bạn học tốt Graphs, Trees, BFS, Sliding Window với Deque và các hệ thống xử lý tác vụ theo thứ tự.
