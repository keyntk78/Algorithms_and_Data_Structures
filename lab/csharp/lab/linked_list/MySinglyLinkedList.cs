using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Lab.linked_list
{
    public class MySinglyLinkedList<T>
    {
        private class Node
        {
            public T Value;
            public Node? Next;

            public Node(T value)
            {
                Value = value;
                Next = null;
            }
        }

        private Node? _head;
        private Node? _tail;
        private int _size;

        public int Count => _size;

        // Hàm Prepend thêm một phần tử vào đầu danh sách liên kết
        public void Prepend(T value) {
            // Tạo một nút mới với giá trị được truyền vào
            var node = new Node(value);

            // Liên kết nút mới với nút hiện tại ở đầu danh sách
            node.Next = _head;

            // Cập nhật _head để trỏ đến nút mới
            _head = node;

            if (_tail == null)
            {
                _tail = node;
            }

            _size++;
        }

        // Hàm Append thêm một phần tử vào cuối danh sách liên kết
        public void Append(T value)
        {
            // Tạo một nút mới với giá trị được truyền vào
            var node = new Node(value);

            // Nếu danh sách rỗng, cập nhật _head và _tail để trỏ đến nút mới
            if (_head == null)
            {
                _head = node;
                _tail = node;
            }
            else
            {
                // Nếu danh sách không rỗng, liên kết nút mới với nút hiện tại ở cuối danh sách
                _tail!.Next = node;
                _tail = node;
            }

            _size++;
        }

        // Hàm InsertAt chèn một phần tử vào vị trí index trong danh sách liên kết
        public void InsertAt(int index, T value)
        {

            // Kiểm tra xem index có hợp lệ hay không
            if (index < 0 || index > _size)
            {
                throw new IndexOutOfRangeException();
            }

            // Nếu index là 0, gọi hàm Prepend để thêm phần tử vào đầu danh sách
            if (index == 0)
            {
                Prepend(value);
                return;
            }

            // Nếu index bằng _size, gọi hàm Append để thêm phần tử vào cuối danh sách
            if (index == _size)
            {
                Append(value);
                return;
            }

            // Nếu index nằm trong khoảng từ 1 đến _size - 1, tìm nút trước vị trí index và chèn phần tử mới vào danh sách
            Node prev = GetNode(index - 1);
            var node = new Node(value);
            node.Next = prev.Next;
            prev.Next = node;
            _size++;
        }

       

        // Hàm RemoveAt xóa phần tử tại vị trí index trong danh sách liên kết và trả về giá trị của phần tử bị xóa
        public T RemoveAt(int index)
        {
            // Kiểm tra xem index có hợp lệ hay không
            if (index < 0 || index >= _size)
            {
                throw new IndexOutOfRangeException();
            }

            // Nếu index là 0, xóa phần tử ở đầu danh sách
            if (index == 0)
            {
                // Lưu giá trị của phần tử bị xóa để trả về
                T removed = _head!.Value;
                _head = _head.Next;
                _size--;

                if (_size == 0)
                {
                    _tail = null;
                }

                return removed;
            }

            // Nếu index nằm trong khoảng từ 1 đến _size - 1, tìm nút trước vị trí index và xóa phần tử tại vị trí index
            Node prev = GetNode(index - 1);
            Node removedNode = prev.Next!;
            prev.Next = removedNode.Next;

            // Nếu phần tử bị xóa là phần tử cuối cùng, cập nhật _tail để trỏ đến nút trước đó
            if (removedNode == _tail)
            {
                _tail = prev;
            }

            _size--;
            return removedNode.Value;
        }

        // Hàm Contains kiểm tra xem danh sách liên kết có chứa phần tử value hay không
        public bool Contains(T value)
        {
            Node? current = _head;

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

        // Hàm Reverse đảo ngược danh sách liên kết
        public void Reverse()
        {
            Node? prev = null;
            Node? current = _head;
            _tail = _head;

            while (current != null)
            {
                Node? nextNode = current.Next;
                current.Next = prev;
                prev = current;
                current = nextNode;
            }

            _head = prev;
        }

        // Hàm Print in ra các phần tử trong danh sách liên kết
        public void Print()
        {
            Node? current = _head;

            while (current != null)
            {
                Console.Write(current.Value + " ");
                current = current.Next;
            }

            Console.WriteLine();
        }

        // Hàm GetNode trả về nút tại vị trí index trong danh sách liên kết
        private Node GetNode(int index)
        {

            Node current = _head!; // Sử dụng toán tử ! để chỉ ra rằng _head không phải là null tại thời điểm này

            // Duyệt qua danh sách liên kết để tìm nút tại vị trí index
            for (int i = 0; i < index; i++)
            {
                current = current.Next!;
            }

            return current;
        }
    }
}
