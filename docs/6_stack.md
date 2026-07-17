# Stack Guide

Bài viết này giải thích **Stack** từ khái niệm, nguyên lý hoạt động, mô phỏng trực quan, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các cấu trúc/hàm có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

> Bài trước: [5_Insertion_Sort_Guide.md](5_Insertion_Sort_Guide.md)
>
> Nền tảng liên quan: [1_array.md](1_array.md), [2_linked_list.md](2_linked_list.md)

---

## 1. Khái niệm

**Stack** là cấu trúc dữ liệu hoạt động theo nguyên tắc:

> **LIFO** - Last In, First Out: phần tử vào sau cùng sẽ được lấy ra đầu tiên.

Hãy tưởng tượng một chồng đĩa:

- Muốn thêm đĩa, bạn đặt lên trên cùng.
- Muốn lấy đĩa, bạn lấy từ trên cùng.
- Không lấy trực tiếp cái ở giữa nếu vẫn giữ đúng nguyên tắc stack.

```text
Top
 |
 v
[30]  <- vào sau cùng, ra đầu tiên
[20]
[10]
```

### Các thao tác chính

| Thao tác | Ý nghĩa |
| -------- | ------- |
| `push(x)` | Thêm `x` vào đỉnh stack |
| `pop()` | Lấy và xóa phần tử ở đỉnh stack |
| `peek()` / `top()` | Xem phần tử ở đỉnh nhưng không xóa |
| `isEmpty()` | Kiểm tra stack có rỗng không |
| `size()` | Lấy số phần tử hiện có |

Ví dụ:

```text
push(10) -> [10]
push(20) -> [10, 20]
push(30) -> [10, 20, 30]
pop()    -> lấy 30, còn [10, 20]
peek()   -> xem 20, stack vẫn [10, 20]
```

### Tính chất chính

| Tính chất | Giá trị |
| -------- | ------- |
| Nguyên tắc | LIFO |
| Truy cập phần tử giữa | Không trực tiếp |
| Thêm/xóa ở đỉnh | O(1) |
| Cài đặt phổ biến | Dynamic Array hoặc Linked List |
| Dùng nhiều trong thuật toán | Có |
| Rất quan trọng với recursion | Có |

---

## 2. Nguyên lý hoạt động

Stack chỉ làm việc với **đỉnh stack**.

Nếu dùng mảng để cài đặt stack:

```text
data = [10, 20, 30, _, _]
size = 3
top index = size - 1 = 2
```

Đỉnh stack là:

```text
data[size - 1]
```

### 2.1 Push

Thêm phần tử vào cuối vùng đang dùng:

```text
push(40)

Trước:
data = [10, 20, 30, _, _]
size = 3

Sau:
data = [10, 20, 30, 40, _]
size = 4
```

Với dynamic array, `push` thường là **O(1)** khấu hao.

### 2.2 Pop

Lấy phần tử cuối vùng đang dùng rồi giảm `size`:

```text
pop()

Trước:
data = [10, 20, 30, 40, _]
size = 4

Lấy data[size - 1] = 40

Sau:
data = [10, 20, 30, _, _]
size = 3
```

`pop` là **O(1)**.

### 2.3 Peek / Top

Chỉ xem phần tử ở đỉnh, không xóa:

```text
peek()

data = [10, 20, 30, _, _]
size = 3

return data[size - 1] = 30
```

`peek` là **O(1)**.

### 2.4 Stack rỗng

Stack rỗng khi:

```text
size == 0
```

Không được `pop` hoặc `peek` khi stack rỗng.

---

## 3. Mô phỏng

### 3.1 Sơ đồ hoạt động

```mermaid
flowchart TD
    A["Bắt đầu"] --> B{"Thao tác là gì?"}
    B -- "push(x)" --> C["Đưa x lên đỉnh stack"]
    C --> D["size tăng 1"]
    B -- "pop()" --> E{"Stack rỗng?"}
    E -- "Có" --> F["Báo lỗi underflow"]
    E -- "Không" --> G["Lấy phần tử ở đỉnh"]
    G --> H["Xóa đỉnh và size giảm 1"]
    B -- "peek()" --> I{"Stack rỗng?"}
    I -- "Có" --> J["Báo lỗi"]
    I -- "Không" --> K["Trả về phần tử ở đỉnh"]
    D --> L["Hoàn tất"]
    F --> L
    H --> L
    J --> L
    K --> L
```

### 3.2 Mô phỏng các thao tác

Thực hiện lần lượt:

```text
push(10)
push(20)
push(30)
peek()
pop()
push(40)
pop()
```

| Bước | Thao tác | Kết quả | Đỉnh stack |
| ---- | -------- | ------- | ---------- |
| 1 | `push(10)` | `[10]` | `10` |
| 2 | `push(20)` | `[10, 20]` | `20` |
| 3 | `push(30)` | `[10, 20, 30]` | `30` |
| 4 | `peek()` | `[10, 20, 30]` | `30` |
| 5 | `pop()` | `[10, 20]` | `20` |
| 6 | `push(40)` | `[10, 20, 40]` | `40` |
| 7 | `pop()` | `[10, 20]` | `20` |

### 3.3 Hình dung theo chiều dọc

```text
Sau push(10), push(20), push(30):

Top
 |
 v
[30]
[20]
[10]
```

Sau `pop()`:

```text
Top
 |
 v
[20]
[10]
```

Sau `push(40)`:

```text
Top
 |
 v
[40]
[20]
[10]
```

### 3.4 Mô phỏng resize khi stack đầy

Giả sử stack dùng dynamic array:

```text
data = [10, 20]
size = 2
capacity = 2
```

Gọi:

```text
push(30)
```

Vì `size == capacity`, stack cần resize:

```text
Bước 1: cấp mảng mới gấp đôi capacity
old: [10, 20]
new: [_, _, _, _]

Bước 2: copy dữ liệu
new: [10, 20, _, _]

Bước 3: thêm 30
new: [10, 20, 30, _]

size = 3
capacity = 4
```

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây tự triển khai stack bằng **dynamic array nội bộ**.

Các thao tác có:

- `Push`
- `Pop`
- `Peek`
- `IsEmpty`
- `Count`

### 4.1 C#

```csharp
using System;

public class ArrayStack<T>
{
    private T[] data;
    private int size;

    public ArrayStack()
    {
        data = new T[1];
        size = 0;
    }

    public int Count => size;

    public bool IsEmpty()
    {
        return size == 0;
    }

    public void Push(T value)
    {
        if (size == data.Length)
        {
            Resize(data.Length * 2);
        }

        data[size] = value;
        size++;
    }

    public T Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        T value = data[size - 1];
        data[size - 1] = default!;
        size--;
        return value;
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        return data[size - 1];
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
}

public class Program
{
    public static void Main()
    {
        var stack = new ArrayStack<int>();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine(stack.Peek()); // 30
        Console.WriteLine(stack.Pop());  // 30
        Console.WriteLine(stack.Pop());  // 20
    }
}
```

### 4.2 Python

```python
class ArrayStack:
    def __init__(self):
        self._data = [None]
        self._size = 0

    def __len__(self):
        return self._size

    def is_empty(self):
        return self._size == 0

    def push(self, value):
        if self._size == len(self._data):
            self._resize(len(self._data) * 2)

        self._data[self._size] = value
        self._size += 1

    def pop(self):
        if self.is_empty():
            raise IndexError("stack is empty")

        value = self._data[self._size - 1]
        self._data[self._size - 1] = None
        self._size -= 1
        return value

    def peek(self):
        if self.is_empty():
            raise IndexError("stack is empty")

        return self._data[self._size - 1]

    def _resize(self, new_capacity):
        new_data = [None] * new_capacity

        for i in range(self._size):
            new_data[i] = self._data[i]

        self._data = new_data


stack = ArrayStack()
stack.push(10)
stack.push(20)
stack.push(30)

print(stack.peek())  # 30
print(stack.pop())   # 30
print(stack.pop())   # 20
```

### 4.3 TypeScript

```typescript
class ArrayStack<T> {
  private data: Array<T | undefined>;
  private size: number;

  constructor() {
    this.data = new Array(1);
    this.size = 0;
  }

  get length(): number {
    return this.size;
  }

  isEmpty(): boolean {
    return this.size === 0;
  }

  push(value: T): void {
    if (this.size === this.data.length) {
      this.resize(this.data.length * 2);
    }

    this.data[this.size] = value;
    this.size++;
  }

  pop(): T {
    if (this.isEmpty()) {
      throw new Error("Stack is empty");
    }

    const value = this.data[this.size - 1] as T;
    this.data[this.size - 1] = undefined;
    this.size--;
    return value;
  }

  peek(): T {
    if (this.isEmpty()) {
      throw new Error("Stack is empty");
    }

    return this.data[this.size - 1] as T;
  }

  private resize(newCapacity: number): void {
    const newData = new Array<T | undefined>(newCapacity);

    for (let i = 0; i < this.size; i++) {
      newData[i] = this.data[i];
    }

    this.data = newData;
  }
}

const stack = new ArrayStack<number>();
stack.push(10);
stack.push(20);
stack.push(30);

console.log(stack.peek()); // 30
console.log(stack.pop());  // 30
console.log(stack.pop());  // 20
```

### 4.4 Java

```java
public class ArrayStack<T> {
    private Object[] data;
    private int size;

    public ArrayStack() {
        data = new Object[1];
        size = 0;
    }

    public int size() {
        return size;
    }

    public boolean isEmpty() {
        return size == 0;
    }

    public void push(T value) {
        if (size == data.length) {
            resize(data.length * 2);
        }

        data[size] = value;
        size++;
    }

    @SuppressWarnings("unchecked")
    public T pop() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }

        T value = (T) data[size - 1];
        data[size - 1] = null;
        size--;
        return value;
    }

    @SuppressWarnings("unchecked")
    public T peek() {
        if (isEmpty()) {
            throw new IllegalStateException("Stack is empty");
        }

        return (T) data[size - 1];
    }

    private void resize(int newCapacity) {
        Object[] newData = new Object[newCapacity];

        for (int i = 0; i < size; i++) {
            newData[i] = data[i];
        }

        data = newData;
    }

    public static void main(String[] args) {
        ArrayStack<Integer> stack = new ArrayStack<>();

        stack.push(10);
        stack.push(20);
        stack.push(30);

        System.out.println(stack.peek()); // 30
        System.out.println(stack.pop());  // 30
        System.out.println(stack.pop());  // 20
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <stdexcept>
using namespace std;

template <typename T>
class ArrayStack {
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

public:
    ArrayStack() {
        capacityValue = 1;
        sizeValue = 0;
        data = new T[capacityValue];
    }

    ArrayStack(const ArrayStack&) = delete;
    ArrayStack& operator=(const ArrayStack&) = delete;

    ~ArrayStack() {
        delete[] data;
    }

    int size() const {
        return sizeValue;
    }

    bool isEmpty() const {
        return sizeValue == 0;
    }

    void push(T value) {
        if (sizeValue == capacityValue) {
            resize(capacityValue * 2);
        }

        data[sizeValue] = value;
        sizeValue++;
    }

    T pop() {
        if (isEmpty()) {
            throw runtime_error("Stack is empty");
        }

        sizeValue--;
        return data[sizeValue];
    }

    T peek() const {
        if (isEmpty()) {
            throw runtime_error("Stack is empty");
        }

        return data[sizeValue - 1];
    }
};

int main() {
    ArrayStack<int> stack;

    stack.push(10);
    stack.push(20);
    stack.push(30);

    cout << stack.peek() << endl; // 30
    cout << stack.pop() << endl;  // 30
    cout << stack.pop() << endl;  // 20

    return 0;
}
```

---

## 5. Cấu trúc có sẵn trong từng ngôn ngữ

Khi làm thực tế, thường dùng stack có sẵn hoặc dùng dynamic array làm stack.

### C#

```csharp
var stack = new Stack<int>();

stack.Push(10);
stack.Push(20);
stack.Push(30);

Console.WriteLine(stack.Peek()); // 30
Console.WriteLine(stack.Pop());  // 30
```

Ghi nhớ:

- `Stack<T>` nằm trong `System.Collections.Generic`.
- `Push`, `Pop`, `Peek` đều O(1).
- `Pop` hoặc `Peek` khi rỗng sẽ ném exception.

### Python

```python
stack = []

stack.append(10)
stack.append(20)
stack.append(30)

print(stack[-1])    # peek -> 30
print(stack.pop())  # pop  -> 30
```

Hoặc dùng `deque`:

```python
from collections import deque

stack = deque()
stack.append(10)
stack.append(20)
print(stack.pop())
```

Ghi nhớ:

- Dùng `list.append()` và `list.pop()` ở cuối là cách phổ biến.
- Không dùng `pop(0)` cho stack vì đó là đầu list và tốn O(n).
- `deque` cũng dùng tốt nếu cần thao tác ở hai đầu.

### TypeScript

```typescript
const stack: number[] = [];

stack.push(10);
stack.push(20);
stack.push(30);

console.log(stack[stack.length - 1]); // peek -> 30
console.log(stack.pop());             // pop  -> 30
```

Ghi nhớ:

- JavaScript/TypeScript không có class Stack chuẩn.
- Dùng `Array.push()` và `Array.pop()` là phổ biến.
- Tránh dùng `shift()`/`unshift()` cho stack vì thường O(n).

### Java

```java
import java.util.ArrayDeque;
import java.util.Deque;

Deque<Integer> stack = new ArrayDeque<>();

stack.push(10);
stack.push(20);
stack.push(30);

System.out.println(stack.peek()); // 30
System.out.println(stack.pop());  // 30
```

Ghi nhớ:

- Nên dùng `ArrayDeque` cho stack hiện đại.
- `java.util.Stack` là class cũ, thường không được khuyến nghị cho code mới.
- `push`, `pop`, `peek` đều O(1).

### C++

```cpp
#include <stack>
#include <iostream>
using namespace std;

stack<int> st;

st.push(10);
st.push(20);
st.push(30);

cout << st.top() << endl; // 30
st.pop();                 // pop không trả về giá trị
cout << st.top() << endl; // 20
```

Ghi nhớ:

- `std::stack<T>` là container adapter.
- `top()` để xem đỉnh.
- `pop()` chỉ xóa, không trả về phần tử.
- Có thể dùng `vector` trực tiếp với `push_back`, `pop_back`, `back`.

---

## 6. Khi nào sử dụng Stack?

Nên dùng Stack khi bài toán có tính chất:

- Cần xử lý phần tử mới nhất trước.
- Cần quay lui/backtracking.
- Cần undo/redo.
- Cần kiểm tra ngoặc hợp lệ.
- Cần duyệt DFS không dùng recursion.
- Cần mô phỏng call stack.
- Cần xử lý biểu thức toán học.
- Cần tìm phần tử gần nhất bên trái/phải theo điều kiện, ví dụ monotonic stack.

Không nên dùng Stack khi:

- Cần truy cập phần tử ở giữa thường xuyên.
- Cần tìm kiếm nhanh theo key.
- Cần xử lý theo thứ tự vào trước ra trước, lúc đó nên dùng Queue.
- Cần sắp xếp hoặc binary search trực tiếp trên dữ liệu.

Quy tắc thực tế:

> Nếu bài toán có câu chuyện "quay lại bước trước", "đóng cái mới mở gần nhất", hoặc "xử lý phần tử gần nhất trước", hãy nghĩ đến Stack.

---

## 7. Độ phức tạp

### Stack dùng Dynamic Array

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| `push` | O(1) khấu hao | Thường O(1), thỉnh thoảng resize O(n) |
| `pop` | O(1) | Xóa phần tử cuối |
| `peek` / `top` | O(1) | Xem phần tử cuối |
| `isEmpty` | O(1) | Kiểm tra `size == 0` |
| `size` | O(1) | Nếu có biến lưu size |
| Tìm kiếm | O(n) | Phải duyệt |
| Bộ nhớ | O(n) | Lưu `n` phần tử |

### Stack dùng Linked List

| Thao tác | Độ phức tạp | Giải thích |
| -------- | :---------: | ---------- |
| `push` ở đầu | O(1) | Tạo node mới, cập nhật head |
| `pop` ở đầu | O(1) | Cập nhật head |
| `peek` | O(1) | Xem head |
| Bộ nhớ | O(n) | Mỗi node tốn thêm con trỏ |

### So sánh hai cách cài đặt

| Cài đặt | Ưu điểm | Nhược điểm |
| ------- | ------- | ---------- |
| Dynamic Array | Cache tốt, đơn giản, ít overhead | Có resize thỉnh thoảng O(n) |
| Linked List | Push/pop O(1) ổn định, không resize | Tốn thêm bộ nhớ cho node, cache kém hơn |

---

## 8. Ứng dụng kinh điển: Valid Parentheses

Bài toán:

> Cho chuỗi chỉ gồm `()[]{}`, kiểm tra ngoặc có hợp lệ không.

Ví dụ hợp lệ:

```text
"()[]{}"
"([{}])"
```

Ví dụ không hợp lệ:

```text
"(]"
"([)]"
"((("
```

Ý tưởng dùng Stack:

- Gặp ngoặc mở `(`, `[`, `{` thì push vào stack.
- Gặp ngoặc đóng `)`, `]`, `}` thì kiểm tra đỉnh stack có phải cặp tương ứng không.
- Nếu không khớp hoặc stack rỗng khi gặp ngoặc đóng, chuỗi không hợp lệ.
- Cuối cùng stack phải rỗng.

### Mô phỏng `"([{}])"`

| Ký tự | Hành động | Stack |
| ----- | --------- | ----- |
| `(` | push | `[(]` |
| `[` | push | `[(, []` |
| `{` | push | `[(, [, {]` |
| `}` | pop `{` vì khớp | `[(, []` |
| `]` | pop `[` vì khớp | `[(]` |
| `)` | pop `(` vì khớp | `[]` |

Stack rỗng ở cuối, chuỗi hợp lệ.

### Code C#

```csharp
static bool IsValid(string s)
{
    var stack = new Stack<char>();
    var pairs = new Dictionary<char, char>
    {
        [')'] = '(',
        [']'] = '[',
        ['}'] = '{'
    };

    foreach (char c in s)
    {
        if (c == '(' || c == '[' || c == '{')
        {
            stack.Push(c);
        }
        else if (pairs.ContainsKey(c))
        {
            if (stack.Count == 0 || stack.Pop() != pairs[c])
            {
                return false;
            }
        }
    }

    return stack.Count == 0;
}
```

### Code Python

```python
def is_valid(s: str) -> bool:
    stack = []
    pairs = {
        ")": "(",
        "]": "[",
        "}": "{",
    }

    for c in s:
        if c in "([{":
            stack.append(c)
        elif c in pairs:
            if not stack or stack.pop() != pairs[c]:
                return False

    return not stack
```

### Code TypeScript

```typescript
function isValid(s: string): boolean {
  const stack: string[] = [];
  const pairs = new Map<string, string>([
    [")", "("],
    ["]", "["],
    ["}", "{"],
  ]);

  for (const c of s) {
    if (c === "(" || c === "[" || c === "{") {
      stack.push(c);
    } else if (pairs.has(c)) {
      if (stack.length === 0 || stack.pop() !== pairs.get(c)) {
        return false;
      }
    }
  }

  return stack.length === 0;
}
```

### Code Java

```java
import java.util.ArrayDeque;
import java.util.Deque;
import java.util.Map;

static boolean isValid(String s) {
    Deque<Character> stack = new ArrayDeque<>();
    Map<Character, Character> pairs = Map.of(
        ')', '(',
        ']', '[',
        '}', '{'
    );

    for (char c : s.toCharArray()) {
        if (c == '(' || c == '[' || c == '{') {
            stack.push(c);
        } else if (pairs.containsKey(c)) {
            if (stack.isEmpty() || stack.pop() != pairs.get(c)) {
                return false;
            }
        }
    }

    return stack.isEmpty();
}
```

### Code C++

```cpp
#include <stack>
#include <string>
#include <unordered_map>
using namespace std;

bool isValid(string s) {
    stack<char> st;
    unordered_map<char, char> pairs = {
        {')', '('},
        {']', '['},
        {'}', '{'}
    };

    for (char c : s) {
        if (c == '(' || c == '[' || c == '{') {
            st.push(c);
        } else if (pairs.count(c)) {
            if (st.empty() || st.top() != pairs[c]) {
                return false;
            }
            st.pop();
        }
    }

    return st.empty();
}
```

Độ phức tạp:

| Thành phần | Độ phức tạp |
| ---------- | :---------: |
| Thời gian | O(n) |
| Bộ nhớ | O(n) |

---

## 9. Pattern quan trọng với Stack

### 9.1 Matching Pairs

Dùng để kiểm tra các cặp mở/đóng:

- Ngoặc.
- Thẻ HTML/XML.
- Begin/end trong parser.

Ý tưởng:

```text
Gặp mở -> push
Gặp đóng -> pop và kiểm tra khớp
```

### 9.2 Undo / Redo

Undo thường dùng stack:

```text
actionStack.push(action)
undo -> actionStack.pop()
```

Redo có thể dùng stack thứ hai:

```text
undoStack
redoStack
```

### 9.3 DFS không dùng recursion

Stack có thể thay thế call stack của recursion:

```text
stack.push(start)

while stack not empty:
    node = stack.pop()
    visit node
    push neighbors
```

### 9.4 Monotonic Stack

Stack đơn điệu giữ các phần tử theo thứ tự tăng hoặc giảm.

Ứng dụng:

- Next Greater Element.
- Daily Temperatures.
- Largest Rectangle in Histogram.
- Remove K Digits.

Ví dụ ý tưởng Next Greater Element:

```text
Giữ stack các phần tử chưa tìm được số lớn hơn bên phải.
Khi gặp số mới lớn hơn đỉnh stack, pop ra và gán kết quả.
```

### 9.5 Expression Evaluation

Stack dùng trong:

- Chuyển infix sang postfix.
- Tính biểu thức postfix.
- Xử lý độ ưu tiên toán tử.

Ví dụ postfix:

```text
2 3 + 4 *

push 2
push 3
gặp + -> pop 3, pop 2, push 5
push 4
gặp * -> pop 4, pop 5, push 20
```

Kết quả là `20`.

---

## 10. Lỗi thường gặp

### 10.1 Pop khi stack rỗng

Sai:

```text
value = stack.pop()
```

khi chưa kiểm tra stack có rỗng không.

Đúng:

```text
if stack is not empty:
    value = stack.pop()
```

### 10.2 Nhầm Stack với Queue

Stack:

```text
Last In, First Out
```

Queue:

```text
First In, First Out
```

Nếu bài toán cần xử lý phần tử vào trước ra trước, dùng Queue thay vì Stack.

### 10.3 Quên rằng `peek` không xóa phần tử

```text
peek() chỉ xem đỉnh.
pop() mới xóa đỉnh.
```

Nếu cần lấy ra và loại bỏ, dùng `pop`.

### 10.4 Sai chỉ số đỉnh khi tự cài bằng mảng

Nếu `size` là số phần tử đang dùng, index đỉnh là:

```text
size - 1
```

Không phải:

```text
size
```

### 10.5 Dùng `pop(0)` trong Python

Sai nếu muốn stack hiệu quả:

```python
stack.pop(0)
```

Vì xóa đầu list làm các phần tử còn lại bị dịch, tốn O(n).

Đúng:

```python
stack.pop()
```

### 10.6 Dùng `shift()` trong TypeScript cho stack

Sai nếu muốn stack hiệu quả:

```typescript
stack.shift();
```

Đúng:

```typescript
stack.pop();
```

### 10.7 Nhầm `std::stack::pop()` trong C++

Trong C++, `pop()` không trả về giá trị.

Sai:

```cpp
int x = st.pop();
```

Đúng:

```cpp
int x = st.top();
st.pop();
```

### 10.8 Quên stack có thể làm bộ nhớ tăng O(n)

Một số bài nhìn tưởng chỉ duyệt một lần, nhưng stack có thể lưu nhiều phần tử:

```text
Worst case memory = O(n)
```

Ví dụ chuỗi toàn ngoặc mở:

```text
"((((((((("
```

---

## 11. So sánh Stack với cấu trúc khác

| Cấu trúc | Nguyên tắc | Thêm | Xóa | Truy cập giữa | Ứng dụng |
| -------- | ---------- | :--: | :--: | :-----------: | -------- |
| Stack | LIFO | O(1) | O(1) | Không | Undo, DFS, ngoặc, parser |
| Queue | FIFO | O(1) | O(1) | Không | BFS, hàng đợi tác vụ |
| Array | Theo index | O(1) cuối | O(1) cuối | O(1) | Lưu danh sách, random access |
| Linked List | Theo liên kết | O(1) đầu | O(1) đầu | O(n) | Đổi liên kết |
| Hash Table | Theo key | O(1) TB | O(1) TB | Không | Tìm kiếm nhanh |

---

## 12. Bài tập tự luyện

1. Tự triển khai Stack bằng Dynamic Array.
2. Tự triển khai Stack bằng Linked List.
3. Viết hàm kiểm tra ngoặc hợp lệ.
4. Viết hàm đảo ngược chuỗi bằng stack.
5. Viết hàm chuyển số thập phân sang nhị phân bằng stack.
6. Viết DFS dùng stack thay vì recursion.
7. Viết hàm tính biểu thức postfix.
8. Làm bài Next Greater Element bằng monotonic stack.
9. Làm bài Daily Temperatures bằng monotonic stack.
10. Giải thích vì sao `push`, `pop`, `peek` là O(1).
11. So sánh stack dùng array và stack dùng linked list.
12. Giải thích call stack khi một hàm recursive chạy.

---

## 13. Tóm tắt

Stack là cấu trúc dữ liệu hoạt động theo nguyên tắc **LIFO**:

- Phần tử vào sau cùng được lấy ra đầu tiên.
- `push` thêm vào đỉnh.
- `pop` lấy và xóa đỉnh.
- `peek/top` xem đỉnh nhưng không xóa.
- `push`, `pop`, `peek` thường là `O(1)`.
- Bộ nhớ là `O(n)`.
- Có thể cài bằng Dynamic Array hoặc Linked List.
- Dùng nhiều trong kiểm tra ngoặc, undo/redo, DFS, recursion, parser và monotonic stack.

Stack là một trong những cấu trúc dữ liệu cơ bản nhất. Nắm chắc Stack sẽ giúp bạn học tốt recursion, backtracking, DFS, expression parsing và nhiều bài thuật toán kinh điển.
