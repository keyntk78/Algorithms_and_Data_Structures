# Linked List Guide

Bài viết này giải thích **Linked List** từ khái niệm, nguyên lý hoạt động, mô phỏng trực quan, cách tự triển khai bằng **C#**, **Python**, **TypeScript**, **Java**, **C++**, các cấu trúc có sẵn trong từng ngôn ngữ, khi nào nên dùng và độ phức tạp.

Trọng tâm của bài là **Singly Linked List** vì đây là dạng thường gặp nhất trong các bài thuật toán cơ bản.

> Bài trước: [01-array.md](1_array.md)


---

## 1. Khái niệm

**Linked List** là cấu trúc dữ liệu gồm nhiều **node** nối với nhau bằng con trỏ/liên kết.

Mỗi node thường có:

- `value`: giá trị được lưu.
- `next`: liên kết đến node kế tiếp.

Ví dụ một Singly Linked List:

```text
head
 |
 v
[10 | next] -> [20 | next] -> [30 | next] -> null
```

Khác với Array, các phần tử trong Linked List **không cần nằm liên tiếp trong bộ nhớ**. Mỗi node biết node tiếp theo là ai.

### So sánh nhanh với Array

| Tiêu chí               | Array                                | Linked List                  |
| ---------------------- | ------------------------------------ | ---------------------------- |
| Bộ nhớ                 | Thường liên tục                      | Các node rời nhau            |
| Truy cập `arr[i]`      | O(1)                                 | O(n)                         |
| Thêm/xóa đầu danh sách | O(n) nếu phải dịch phần tử           | O(1)                         |
| Thêm/xóa giữa          | O(n) do dịch phần tử hoặc tìm vị trí | O(1) nếu đã có node trước đó |
| Duyệt tuần tự          | O(n)                                 | O(n)                         |
| Cache CPU              | Tốt hơn                              | Kém hơn                      |
| Bộ nhớ phụ mỗi phần tử | Ít                                   | Tốn thêm con trỏ `next`      |

### Các loại Linked List

| Loại                 | Mô tả                                      |
| -------------------- | ------------------------------------------ |
| Singly Linked List   | Mỗi node chỉ trỏ đến node kế tiếp          |
| Doubly Linked List   | Mỗi node trỏ đến cả node trước và node sau |
| Circular Linked List | Node cuối trỏ lại node đầu                 |

Singly Linked List:

```text
[A] -> [B] -> [C] -> null
```

Doubly Linked List:

```text
null <- [A] <-> [B] <-> [C] -> null
```

Circular Linked List:

```text
[A] -> [B] -> [C]
 ^             |
 |-------------|
```

---

## 2. Nguyên lý hoạt động

### 2.1 Node

Một node đơn giản có dạng:

```text
Node:
    value
    next
```

Ví dụ:

```text
[value = 10 | next = địa chỉ node 20]
```

Nếu `next = null`, nghĩa là node đó là node cuối.

### 2.2 Head và Tail

Linked List thường giữ:

- `head`: node đầu tiên.
- `tail`: node cuối cùng, nếu muốn append cuối nhanh hơn.
- `size`: số lượng node, nếu muốn lấy độ dài O(1).

```text
head                         tail
 |                            |
 v                            v
[10] -> [20] -> [30] -> [40] -> null
```

Nếu danh sách rỗng:

```text
head = null
tail = null
size = 0
```

### 2.3 Duyệt Linked List

Không thể nhảy thẳng đến index như Array. Muốn đi đến node thứ `i`, phải bắt đầu từ `head` và đi từng node:

```text
current = head

while current != null:
    visit current.value
    current = current.next
```

Vì phải đi tuần tự, truy cập theo index là **O(n)**.

### 2.4 Thêm vào đầu danh sách

Thêm `5` vào đầu:

```text
Ban đầu:
head
 |
 v
[10] -> [20] -> [30] -> null

Tạo node mới:
[5]

Cho node mới trỏ đến head cũ:
[5] -> [10] -> [20] -> [30] -> null

Cập nhật head:
head
 |
 v
[5] -> [10] -> [20] -> [30] -> null
```

Thêm đầu chỉ cần đổi vài liên kết, nên là **O(1)**.

### 2.5 Thêm vào cuối danh sách

Nếu có `tail`, append cuối là **O(1)**:

```text
Ban đầu:
head                 tail
 |                    |
 v                    v
[10] -> [20] -> [30] -> null

Thêm 40:
tail.next = newNode
tail = newNode

head                         tail
 |                            |
 v                            v
[10] -> [20] -> [30] -> [40] -> null
```

Nếu không có `tail`, phải duyệt từ `head` đến node cuối, nên append cuối là **O(n)**.

### 2.6 Xóa node sau một node cho trước

Giả sử muốn xóa `20`:

```text
prev
 |
 v
[10] -> [20] -> [30] -> null
```

Chỉ cần cho `10` trỏ thẳng đến `30`:

```text
prev.next = prev.next.next

[10] --------> [30] -> null
        [20] bị tách ra
```

Nếu đã có sẵn `prev`, thao tác xóa là **O(1)**.

---

## 3. Mô phỏng

### 3.1 Sơ đồ thêm vào đầu

```mermaid
flowchart TD
    A["Tạo node mới"] --> B["newNode.next = head hiện tại"]
    B --> C["head = newNode"]
    C --> D{"Danh sách trước đó rỗng?"}
    D -- "Có" --> E["tail = newNode"]
    D -- "Không" --> F["Giữ tail cũ"]
    E --> G["Tăng size"]
    F --> G
```

### 3.2 Mô phỏng `prepend(5)`

```text
Ban đầu:
head
 |
 v
[10] -> [20] -> [30] -> null

Bước 1: tạo node mới
[5]

Bước 2: node mới trỏ đến head cũ
[5] -> [10] -> [20] -> [30] -> null

Bước 3: cập nhật head
head
 |
 v
[5] -> [10] -> [20] -> [30] -> null
```

### 3.3 Mô phỏng `insertAt(2, 25)`

Chèn `25` vào index `2`:

```text
index:  0       1       2       3
       [10] -> [20] -> [30] -> [40] -> null
```

Muốn chèn vào index `2`, cần tìm node trước đó là index `1`:

```text
prev
 |
 v
[20] -> [30]
```

Đổi liên kết:

```text
newNode.next = prev.next
prev.next = newNode
```

Kết quả:

```text
index:  0       1       2       3       4
       [10] -> [20] -> [25] -> [30] -> [40] -> null
```

### 3.4 Mô phỏng `removeAt(1)`

Xóa node index `1`:

```text
index:  0       1       2       3
       [10] -> [20] -> [30] -> [40] -> null
```

Tìm node trước node cần xóa:

```text
prev
 |
 v
[10] -> [20] -> [30] -> [40] -> null
```

Cho `prev.next` bỏ qua node `20`:

```text
[10] --------> [30] -> [40] -> null
        [20] bị tách ra
```

Kết quả:

```text
[10] -> [30] -> [40] -> null
```

### 3.5 Sơ đồ đảo ngược Linked List

```mermaid
flowchart TD
    A["prev = null, current = head"] --> B{"current != null?"}
    B -- "Có" --> C["nextNode = current.next"]
    C --> D["current.next = prev"]
    D --> E["prev = current"]
    E --> F["current = nextNode"]
    F --> B
    B -- "Không" --> G["head = prev"]
```

Đảo ngược là pattern cực kỳ quan trọng trong bài Linked List.

---

## 4. Cách triển khai thủ công

Các phiên bản dưới đây triển khai **Singly Linked List** với:

- `Prepend`: thêm đầu.
- `Append`: thêm cuối.
- `InsertAt`: chèn theo index.
- `RemoveAt`: xóa theo index.
- `Contains`: tìm giá trị.
- `Reverse`: đảo ngược danh sách.

### 4.1 C##

```csharp
using System;
using System.Collections.Generic;

public class SinglyLinkedList<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? head;
    private Node? tail;
    private int size;

    public int Count => size;

    public void Prepend(T value)
    {
        var node = new Node(value);
        node.Next = head;
        head = node;

        if (tail == null)
        {
            tail = node;
        }

        size++;
    }

    public void Append(T value)
    {
        var node = new Node(value);

        if (head == null)
        {
            head = node;
            tail = node;
        }
        else
        {
            tail!.Next = node;
            tail = node;
        }

        size++;
    }

    public void InsertAt(int index, T value)
    {
        if (index < 0 || index > size)
        {
            throw new IndexOutOfRangeException();
        }

        if (index == 0)
        {
            Prepend(value);
            return;
        }

        if (index == size)
        {
            Append(value);
            return;
        }

        Node prev = GetNode(index - 1);
        var node = new Node(value);
        node.Next = prev.Next;
        prev.Next = node;
        size++;
    }

    public T RemoveAt(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new IndexOutOfRangeException();
        }

        if (index == 0)
        {
            T removed = head!.Value;
            head = head.Next;
            size--;

            if (size == 0)
            {
                tail = null;
            }

            return removed;
        }

        Node prev = GetNode(index - 1);
        Node removedNode = prev.Next!;
        prev.Next = removedNode.Next;

        if (removedNode == tail)
        {
            tail = prev;
        }

        size--;
        return removedNode.Value;
    }

    public bool Contains(T value)
    {
        Node? current = head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
            {
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public void Reverse()
    {
        Node? prev = null;
        Node? current = head;
        tail = head;

        while (current != null)
        {
            Node? nextNode = current.Next;
            current.Next = prev;
            prev = current;
            current = nextNode;
        }

        head = prev;
    }

    public void Print()
    {
        Node? current = head;

        while (current != null)
        {
            Console.Write(current.Value + " ");
            current = current.Next;
        }

        Console.WriteLine();
    }

    private Node GetNode(int index)
    {
        Node current = head!;

        for (int i = 0; i < index; i++)
        {
            current = current.Next!;
        }

        return current;
    }
}

public class Program
{
    public static void Main()
    {
        var list = new SinglyLinkedList<int>();
        list.Append(10);
        list.Append(20);
        list.Append(40);
        list.InsertAt(2, 30);
        list.Prepend(5);
        list.RemoveAt(1);
        list.Reverse();
        list.Print();
    }
}
```

### 4.2 Python

```python
class Node:
    def __init__(self, value):
        self.value = value
        self.next = None


class SinglyLinkedList:
    def __init__(self):
        self.head = None
        self.tail = None
        self.size = 0

    def __len__(self):
        return self.size

    def prepend(self, value):
        node = Node(value)
        node.next = self.head
        self.head = node

        if self.tail is None:
            self.tail = node

        self.size += 1

    def append(self, value):
        node = Node(value)

        if self.head is None:
            self.head = node
            self.tail = node
        else:
            self.tail.next = node
            self.tail = node

        self.size += 1

    def insert_at(self, index, value):
        if index < 0 or index > self.size:
            raise IndexError("index out of range")

        if index == 0:
            self.prepend(value)
            return

        if index == self.size:
            self.append(value)
            return

        prev = self._get_node(index - 1)
        node = Node(value)
        node.next = prev.next
        prev.next = node
        self.size += 1

    def remove_at(self, index):
        if index < 0 or index >= self.size:
            raise IndexError("index out of range")

        if index == 0:
            removed = self.head
            self.head = self.head.next
            self.size -= 1

            if self.size == 0:
                self.tail = None

            return removed.value

        prev = self._get_node(index - 1)
        removed = prev.next
        prev.next = removed.next

        if removed is self.tail:
            self.tail = prev

        self.size -= 1
        return removed.value

    def contains(self, value):
        current = self.head

        while current is not None:
            if current.value == value:
                return True
            current = current.next

        return False

    def reverse(self):
        prev = None
        current = self.head
        self.tail = self.head

        while current is not None:
            next_node = current.next
            current.next = prev
            prev = current
            current = next_node

        self.head = prev

    def print_list(self):
        current = self.head

        while current is not None:
            print(current.value, end=" ")
            current = current.next

        print()

    def _get_node(self, index):
        current = self.head

        for _ in range(index):
            current = current.next

        return current


lst = SinglyLinkedList()
lst.append(10)
lst.append(20)
lst.append(40)
lst.insert_at(2, 30)
lst.prepend(5)
lst.remove_at(1)
lst.reverse()
lst.print_list()
```

### 4.3 TypeScript

```typescript
class ListNode<T> {
  value: T;
  next: ListNode<T> | null = null;

  constructor(value: T) {
    this.value = value;
  }
}

class SinglyLinkedList<T> {
  private head: ListNode<T> | null = null;
  private tail: ListNode<T> | null = null;
  private size = 0;

  get length(): number {
    return this.size;
  }

  prepend(value: T): void {
    const node = new ListNode(value);
    node.next = this.head;
    this.head = node;

    if (this.tail === null) {
      this.tail = node;
    }

    this.size++;
  }

  append(value: T): void {
    const node = new ListNode(value);

    if (this.head === null) {
      this.head = node;
      this.tail = node;
    } else {
      this.tail!.next = node;
      this.tail = node;
    }

    this.size++;
  }

  insertAt(index: number, value: T): void {
    if (index < 0 || index > this.size) {
      throw new RangeError("index out of range");
    }

    if (index === 0) {
      this.prepend(value);
      return;
    }

    if (index === this.size) {
      this.append(value);
      return;
    }

    const prev = this.getNode(index - 1);
    const node = new ListNode(value);
    node.next = prev.next;
    prev.next = node;
    this.size++;
  }

  removeAt(index: number): T {
    if (index < 0 || index >= this.size) {
      throw new RangeError("index out of range");
    }

    if (index === 0) {
      const removed = this.head!;
      this.head = this.head!.next;
      this.size--;

      if (this.size === 0) {
        this.tail = null;
      }

      return removed.value;
    }

    const prev = this.getNode(index - 1);
    const removed = prev.next!;
    prev.next = removed.next;

    if (removed === this.tail) {
      this.tail = prev;
    }

    this.size--;
    return removed.value;
  }

  contains(value: T): boolean {
    let current = this.head;

    while (current !== null) {
      if (current.value === value) {
        return true;
      }

      current = current.next;
    }

    return false;
  }

  reverse(): void {
    let prev: ListNode<T> | null = null;
    let current = this.head;
    this.tail = this.head;

    while (current !== null) {
      const nextNode = current.next;
      current.next = prev;
      prev = current;
      current = nextNode;
    }

    this.head = prev;
  }

  print(): void {
    let current = this.head;
    const values: T[] = [];

    while (current !== null) {
      values.push(current.value);
      current = current.next;
    }

    console.log(values.join(" "));
  }

  private getNode(index: number): ListNode<T> {
    let current = this.head!;

    for (let i = 0; i < index; i++) {
      current = current.next!;
    }

    return current;
  }
}

const list = new SinglyLinkedList<number>();
list.append(10);
list.append(20);
list.append(40);
list.insertAt(2, 30);
list.prepend(5);
list.removeAt(1);
list.reverse();
list.print();
```

### 4.4 Java

```java
import java.util.Objects;

public class SinglyLinkedList<T> {
    private static class Node<T> {
        T value;
        Node<T> next;

        Node(T value) {
            this.value = value;
        }
    }

    private Node<T> head;
    private Node<T> tail;
    private int size;

    public int size() {
        return size;
    }

    public void prepend(T value) {
        Node<T> node = new Node<>(value);
        node.next = head;
        head = node;

        if (tail == null) {
            tail = node;
        }

        size++;
    }

    public void append(T value) {
        Node<T> node = new Node<>(value);

        if (head == null) {
            head = node;
            tail = node;
        } else {
            tail.next = node;
            tail = node;
        }

        size++;
    }

    public void insertAt(int index, T value) {
        if (index < 0 || index > size) {
            throw new IndexOutOfBoundsException();
        }

        if (index == 0) {
            prepend(value);
            return;
        }

        if (index == size) {
            append(value);
            return;
        }

        Node<T> prev = getNode(index - 1);
        Node<T> node = new Node<>(value);
        node.next = prev.next;
        prev.next = node;
        size++;
    }

    public T removeAt(int index) {
        if (index < 0 || index >= size) {
            throw new IndexOutOfBoundsException();
        }

        if (index == 0) {
            T removed = head.value;
            head = head.next;
            size--;

            if (size == 0) {
                tail = null;
            }

            return removed;
        }

        Node<T> prev = getNode(index - 1);
        Node<T> removedNode = prev.next;
        prev.next = removedNode.next;

        if (removedNode == tail) {
            tail = prev;
        }

        size--;
        return removedNode.value;
    }

    public boolean contains(T value) {
        Node<T> current = head;

        while (current != null) {
            if (Objects.equals(current.value, value)) {
                return true;
            }

            current = current.next;
        }

        return false;
    }

    public void reverse() {
        Node<T> prev = null;
        Node<T> current = head;
        tail = head;

        while (current != null) {
            Node<T> nextNode = current.next;
            current.next = prev;
            prev = current;
            current = nextNode;
        }

        head = prev;
    }

    public void print() {
        Node<T> current = head;

        while (current != null) {
            System.out.print(current.value + " ");
            current = current.next;
        }

        System.out.println();
    }

    private Node<T> getNode(int index) {
        Node<T> current = head;

        for (int i = 0; i < index; i++) {
            current = current.next;
        }

        return current;
    }

    public static void main(String[] args) {
        SinglyLinkedList<Integer> list = new SinglyLinkedList<>();
        list.append(10);
        list.append(20);
        list.append(40);
        list.insertAt(2, 30);
        list.prepend(5);
        list.removeAt(1);
        list.reverse();
        list.print();
    }
}
```

### 4.5 C++

```cpp
#include <iostream>
#include <stdexcept>
using namespace std;

template <typename T>
class SinglyLinkedList {
private:
    struct Node {
        T value;
        Node* next;

        Node(T value) : value(value), next(nullptr) {}
    };

    Node* head;
    Node* tail;
    int sizeValue;

    Node* getNode(int index) const {
        Node* current = head;

        for (int i = 0; i < index; i++) {
            current = current->next;
        }

        return current;
    }

public:
    SinglyLinkedList() : head(nullptr), tail(nullptr), sizeValue(0) {}

    SinglyLinkedList(const SinglyLinkedList&) = delete;
    SinglyLinkedList& operator=(const SinglyLinkedList&) = delete;

    ~SinglyLinkedList() {
        Node* current = head;

        while (current != nullptr) {
            Node* nextNode = current->next;
            delete current;
            current = nextNode;
        }
    }

    int size() const {
        return sizeValue;
    }

    void prepend(T value) {
        Node* node = new Node(value);
        node->next = head;
        head = node;

        if (tail == nullptr) {
            tail = node;
        }

        sizeValue++;
    }

    void append(T value) {
        Node* node = new Node(value);

        if (head == nullptr) {
            head = node;
            tail = node;
        } else {
            tail->next = node;
            tail = node;
        }

        sizeValue++;
    }

    void insertAt(int index, T value) {
        if (index < 0 || index > sizeValue) {
            throw out_of_range("index out of range");
        }

        if (index == 0) {
            prepend(value);
            return;
        }

        if (index == sizeValue) {
            append(value);
            return;
        }

        Node* prev = getNode(index - 1);
        Node* node = new Node(value);
        node->next = prev->next;
        prev->next = node;
        sizeValue++;
    }

    T removeAt(int index) {
        if (index < 0 || index >= sizeValue) {
            throw out_of_range("index out of range");
        }

        if (index == 0) {
            Node* removed = head;
            T value = removed->value;
            head = head->next;
            delete removed;
            sizeValue--;

            if (sizeValue == 0) {
                tail = nullptr;
            }

            return value;
        }

        Node* prev = getNode(index - 1);
        Node* removed = prev->next;
        T value = removed->value;
        prev->next = removed->next;

        if (removed == tail) {
            tail = prev;
        }

        delete removed;
        sizeValue--;
        return value;
    }

    bool contains(T value) const {
        Node* current = head;

        while (current != nullptr) {
            if (current->value == value) {
                return true;
            }

            current = current->next;
        }

        return false;
    }

    void reverse() {
        Node* prev = nullptr;
        Node* current = head;
        tail = head;

        while (current != nullptr) {
            Node* nextNode = current->next;
            current->next = prev;
            prev = current;
            current = nextNode;
        }

        head = prev;
    }

    void print() const {
        Node* current = head;

        while (current != nullptr) {
            cout << current->value << " ";
            current = current->next;
        }

        cout << endl;
    }
};

int main() {
    SinglyLinkedList<int> list;
    list.append(10);
    list.append(20);
    list.append(40);
    list.insertAt(2, 30);
    list.prepend(5);
    list.removeAt(1);
    list.reverse();
    list.print();

    return 0;
}
```

---

## 5. Cấu trúc có sẵn trong từng ngôn ngữ

Không phải ngôn ngữ nào cũng có Linked List chuẩn trong thư viện chính. Trong thực tế, nhiều lúc dùng Array/Dynamic Array vẫn nhanh hơn do cache tốt hơn.

### C#

```csharp
var list = new LinkedList<int>();

list.AddFirst(10);
list.AddLast(20);
list.AddLast(30);
list.RemoveFirst();
list.RemoveLast();
```

Ghi nhớ:

- `LinkedList<T>` trong C# là **Doubly Linked List**.
- Có `AddFirst`, `AddLast`, `RemoveFirst`, `RemoveLast`.
- Nếu cần truy cập theo index nhiều, `List<T>` thường phù hợp hơn.

### Python

```python
from collections import deque

dq = deque()
dq.appendleft(10)
dq.append(20)
dq.append(30)
dq.popleft()
dq.pop()
```

Ghi nhớ:

- Python không có Linked List chuẩn kiểu `LinkedList`.
- `collections.deque` là cấu trúc tối ưu cho thêm/xóa ở hai đầu.
- Nếu cần truy cập index thường xuyên, dùng `list`.
- Nếu đang học thuật toán Linked List, thường tự định nghĩa `Node`.

### TypeScript

```typescript
const arr: number[] = [];

arr.push(10);
arr.push(20);
arr.unshift(5);
arr.shift();
```

Ghi nhớ:

- TypeScript/JavaScript không có Linked List chuẩn.
- `Array` là lựa chọn phổ biến nhất.
- Nếu bài toán yêu cầu Linked List, thường tự tạo class `ListNode`.
- `shift` và `unshift` trên Array có thể O(n) vì phải dịch phần tử.

### Java

```java
import java.util.LinkedList;

LinkedList<Integer> list = new LinkedList<>();

list.addFirst(10);
list.addLast(20);
list.addLast(30);
list.removeFirst();
list.removeLast();
```

Ghi nhớ:

- `java.util.LinkedList` là **Doubly Linked List**.
- Nó implement cả `List` và `Deque`.
- Dùng tốt cho queue/deque.
- Với truy cập index nhiều, `ArrayList` thường nhanh hơn.

### C++

```cpp
#include <forward_list>
#include <list>
using namespace std;

forward_list<int> singly;
singly.push_front(10);
singly.push_front(20);

list<int> doubly;
doubly.push_front(10);
doubly.push_back(20);
doubly.pop_front();
doubly.pop_back();
```

Ghi nhớ:

- `std::forward_list<T>` là Singly Linked List.
- `std::list<T>` là Doubly Linked List.
- `std::vector<T>` thường nhanh hơn nếu chủ yếu duyệt và truy cập theo index.
- Linked List hữu ích khi cần iterator/node ổn định sau insert/delete.

---

## 6. Khi nào sử dụng Linked List?

Nên dùng Linked List khi:

- Cần thêm/xóa đầu danh sách rất thường xuyên.
- Cần thêm/xóa sau một node đã biết trong O(1).
- Không cần truy cập ngẫu nhiên theo index.
- Đang giải bài thuật toán yêu cầu thao tác node/pointer.
- Cần xây Stack/Queue/Deque theo kiểu node.
- Muốn tránh resize/copy như Dynamic Array.

Không nên dùng Linked List khi:

- Cần truy cập `list[i]` nhiều.
- Cần binary search.
- Dữ liệu cần cache-friendly.
- Chỉ append cuối và duyệt tuần tự, vì Dynamic Array thường đơn giản và nhanh hơn.
- Cần tiết kiệm bộ nhớ, vì mỗi node tốn thêm con trỏ.

Quy tắc thực tế:

> Linked List mạnh ở thao tác đổi liên kết, nhưng yếu ở truy cập ngẫu nhiên. Nếu cần index, hãy nghĩ đến Array/List/Vector trước.

---

## 7. Độ phức tạp

### Singly Linked List có `head` và `tail`

| Thao tác                      | Độ phức tạp | Giải thích                       |
| ----------------------------- | :---------: | -------------------------------- |
| Truy cập theo index           |    O(n)     | Phải đi từ `head`                |
| Tìm kiếm theo giá trị         |    O(n)     | Có thể phải duyệt hết            |
| Duyệt toàn bộ                 |    O(n)     | Đi qua từng node                 |
| Thêm đầu                      |    O(1)     | Cập nhật `head`                  |
| Thêm cuối nếu có `tail`       |    O(1)     | Cập nhật `tail.next` và `tail`   |
| Thêm cuối nếu không có `tail` |    O(n)     | Phải tìm node cuối               |
| Chèn theo index               |    O(n)     | Phải tìm node trước index        |
| Chèn sau node đã biết         |    O(1)     | Chỉ đổi liên kết                 |
| Xóa đầu                       |    O(1)     | Cập nhật `head`                  |
| Xóa theo index                |    O(n)     | Phải tìm node trước đó           |
| Xóa sau node đã biết          |    O(1)     | Chỉ đổi liên kết                 |
| Đảo ngược                     |    O(n)     | Duyệt và đổi hướng từng liên kết |
| Bộ nhớ                        |    O(n)     | Mỗi node lưu value và con trỏ    |

### Doubly Linked List

| Thao tác | Độ phức tạp | Ghi chú |
| -------- | :---------: | ------- |
| Thêm đầu/cuối | O(1) | Có head/tail |
| Xóa node đã biết | O(1) | Vì có cả `prev` và `next` |
| Duyệt xuôi/ngược | O(n) | Linh hoạt hơn singly |
| Bộ nhớ | O(n) | Tốn thêm con trỏ `prev` |

---

## 8. Pattern quan trọng trong bài Linked List

### 8.1 Dummy Node

Dummy node là node giả đặt trước `head` để xử lý xóa/chèn ở đầu danh sách dễ hơn.

```text
dummy -> [10] -> [20] -> [30] -> null
```

Khi xóa node đầu, ta vẫn có `prev = dummy`, không cần viết quá nhiều case đặc biệt.

### 8.2 Fast and Slow Pointers

Dùng hai con trỏ:

- `slow` đi 1 bước.
- `fast` đi 2 bước.

Ứng dụng:

- Tìm middle node.
- Phát hiện cycle.
- Tìm điểm bắt đầu cycle.

Ví dụ phát hiện cycle:

```text
Nếu fast gặp slow, danh sách có cycle.
Nếu fast đi đến null, danh sách không có cycle.
```

### 8.3 Reverse Linked List

Đây là pattern nền tảng:

```text
prev = null
current = head

while current != null:
    nextNode = current.next
    current.next = prev
    prev = current
    current = nextNode

head = prev
```

### 8.4 Merge Two Sorted Lists

Thường dùng dummy node để nối dần node nhỏ hơn:

```text
dummy -> ...
tail = dummy

while l1 != null and l2 != null:
    chọn node nhỏ hơn
    tail.next = node đó
    tail = tail.next
```

---

## 9. Lỗi thường gặp

### 9.1 Mất phần còn lại của danh sách

Sai khi đảo ngược:

```text
current.next = prev
current = current.next
```

Sau khi đổi `current.next`, bạn đã mất đường đi đến node tiếp theo.

Đúng:

```text
nextNode = current.next
current.next = prev
current = nextNode
```

Luôn lưu `nextNode` trước khi đổi liên kết.

### 9.2 Quên cập nhật `head`

Khi thêm đầu hoặc xóa đầu, phải cập nhật `head`.

```text
head = newNode
```

hoặc:

```text
head = head.next
```

Nếu không, danh sách vẫn trỏ vào node cũ.

### 9.3 Quên cập nhật `tail`

Nếu xóa node cuối hoặc thêm vào danh sách rỗng, phải cập nhật `tail`.

```text
Nếu danh sách rỗng:
head = newNode
tail = newNode
```

Khi xóa node cuối:

```text
tail = prev
```

### 9.4 Nhầm `current` và `current.next`

Muốn xóa node sau `prev`:

```text
prev.next = prev.next.next
```

Không phải:

```text
prev = prev.next.next
```

Gán sai biến sẽ không thay đổi liên kết trong danh sách.

### 9.5 Không xử lý danh sách rỗng

Trước khi dùng `head.value` hoặc `head.next`, cần chắc chắn `head != null`.

```text
if head == null:
    return
```

### 9.6 Tạo cycle ngoài ý muốn

Nếu gán nhầm:

```text
tail.next = head
```

danh sách sẽ thành vòng tròn. Khi duyệt bằng `while current != null`, vòng lặp có thể chạy mãi.

---

## 10. So sánh nhanh với cấu trúc khác

| Cấu trúc | Truy cập index | Thêm đầu | Thêm cuối | Xóa giữa nếu đã có node | Bộ nhớ phụ | Ghi chú |
| -------- | :------------: | :------: | :-------: | :---------------------: | :--------: | ------- |
| Array / Dynamic Array | O(1) | O(n) | O(1) khấu hao | O(n) | Thấp | Cache tốt |
| Singly Linked List | O(n) | O(1) | O(1) nếu có tail | O(1) nếu có prev | Cao hơn | Một chiều |
| Doubly Linked List | O(n) | O(1) | O(1) | O(1) nếu có node | Cao hơn nữa | Có prev/next |
| Stack | Không dùng index | O(1) | Tùy triển khai | Không chính | Thấp/vừa | LIFO |
| Queue | Không dùng index | O(1) | O(1) | Không chính | Thấp/vừa | FIFO |

---

## 11. Bài tập tự luyện

1. Tự định nghĩa `ListNode` có `value` và `next`.
2. Viết hàm đếm số node trong danh sách.
3. Viết hàm tìm một giá trị trong danh sách.
4. Viết hàm thêm node vào đầu danh sách.
5. Viết hàm thêm node vào cuối danh sách.
6. Viết hàm xóa node đầu tiên có giá trị bằng `target`.
7. Viết hàm đảo ngược linked list.
8. Viết hàm tìm middle node bằng fast/slow pointer.
9. Viết hàm phát hiện cycle.
10. Viết hàm merge hai linked list đã sắp xếp.
11. Viết hàm xóa node thứ `n` từ cuối danh sách.
12. So sánh khi nào nên dùng Linked List thay vì Array.

---

## 12. Tóm tắt

Linked List là cấu trúc dữ liệu gồm các node nối với nhau:

- Mỗi node lưu `value` và `next`.
- `head` trỏ đến node đầu tiên.
- `tail` trỏ đến node cuối nếu muốn append nhanh.
- Truy cập theo index là `O(n)`.
- Thêm/xóa đầu là `O(1)`.
- Thêm cuối là `O(1)` nếu có `tail`.
- Chèn/xóa sau node đã biết là `O(1)`.
- Tìm kiếm và duyệt là `O(n)`.
- Đảo ngược linked list là pattern rất quan trọng.

Linked List rất đáng học vì nó rèn tư duy con trỏ/liên kết, nhưng trong thực tế không phải lúc nào cũng nhanh hơn Array. Chọn Linked List khi bài toán cần đổi liên kết nhiều hơn là truy cập theo index.
