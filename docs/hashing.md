# Hashing

Bài viết về **Hash Table**: cách hoạt động, cách dùng (**Hash Usage**), và cách tự hiện thực
(**Hash Implementation**). Mỗi ví dụ có cả **C#**, **Python**, **TypeScript** và **C++**;
phần giải thích lấy **C#** làm ngôn ngữ chính.

> Chủ đề **Array / Dynamic Array / Prefix Sums** ở bài riêng: [01-array.md](1_array.md).

---

## 1. Hash Table (Bảng băm)

Hash table lưu các cặp **key → value** và cho phép **thêm / tìm / xóa trung bình O(1)**.
Trong C# đó là `Dictionary<TKey, TValue>` (và `HashSet<T>` là hash table chỉ có key);
tương đương ở các ngôn ngữ khác: `dict`/`set` (Python), `Map`/`Set` (TypeScript),
`std::unordered_map`/`std::unordered_set` (C++).

### Ý tưởng cốt lõi

1. Có một mảng (gọi là **bucket**) kích thước `m`.
2. Một **hàm băm** `hash(key)` biến key thành một số nguyên.
3. Vị trí lưu = `hash(key) % m`.

Nhờ tính được vị trí trực tiếp từ key, ta không phải duyệt → trung bình O(1).

### Collision (Đụng độ)

Hai key khác nhau có thể cho cùng một vị trí (`hash(k1) % m == hash(k2) % m`). Đó là **collision**.
Hai cách xử lý phổ biến:

- **Chaining (nối chuỗi):** mỗi bucket chứa một danh sách các cặp cùng vị trí.
- **Open addressing (dò tuyến tính):** nếu ô đã bị chiếm, tìm ô trống kế tiếp.

Ví dụ minh họa **chaining**:

```
bucket index:   0        1        2        3
                |        |        |        |
              [ ]   ["cat":3]    [ ]    ["dog":5]->["god":9]   <- "dog" và "god" đụng độ
```

### Load factor & resize

**Load factor** = `số phần tử / số bucket`. Khi nó vượt ngưỡng (ví dụ 0.75), hash table sẽ
**tăng số bucket** và **rehash** (tính lại vị trí tất cả key) để giữ chuỗi ngắn → giữ O(1).
Nếu để load factor quá cao, các chuỗi dài ra và thao tác tiến dần về **O(n)** — đó là trường hợp xấu nhất.

### Độ phức tạp

| Thao tác | Trung bình | Xấu nhất |
| -------- | :--------: | :------: |
| Thêm     |    O(1)    |   O(n)   |
| Tìm      |    O(1)    |   O(n)   |
| Xóa      |    O(1)    |   O(n)   |

---

## 2. Hash Usage — Khi nào dùng hash?

Hash table là "vũ khí" phổ biến nhất để **giảm O(n²) xuống O(n)** trong các bài mảng.
Vài mẫu (pattern) hay gặp:

### 2.1 Kiểm tra tồn tại nhanh (dùng `HashSet`)

```csharp
static bool HasDuplicate(int[] nums)
{
    var seen = new HashSet<int>();
    foreach (var x in nums)
    {
        if (seen.Contains(x)) return true;   // O(1) trung bình
        seen.Add(x);
    }
    return false;
}

Console.WriteLine(HasDuplicate(new[] { 1, 2, 3, 1 }));   // True
```

```python
def has_duplicate(nums):
    seen = set()
    for x in nums:
        if x in seen:      # O(1) trung bình
            return True
        seen.add(x)
    return False

print(has_duplicate([1, 2, 3, 1]))   # True
```

```typescript
function hasDuplicate(nums: number[]): boolean {
  const seen = new Set<number>();
  for (const x of nums) {
    if (seen.has(x)) return true;   // O(1) trung bình
    seen.add(x);
  }
  return false;
}

console.log(hasDuplicate([1, 2, 3, 1]));   // true
```

```cpp
#include <unordered_set>
#include <vector>

bool hasDuplicate(const std::vector<int>& nums) {
    std::unordered_set<int> seen;
    for (int x : nums) {
        if (seen.count(x)) return true;   // O(1) trung bình
        seen.insert(x);
    }
    return false;
}

// hasDuplicate({1, 2, 3, 1}) -> true
```

### 2.2 Two Sum — dùng dictionary lưu "giá trị -> chỉ số"

Bài kinh điển: tìm hai chỉ số có tổng bằng `target`. Thay vì duyệt đôi O(n²), ta lưu các số đã
thấy vào dictionary và tra cứu phần bù (`target - x`) trong O(1).

```csharp
static int[] TwoSum(int[] nums, int target)
{
    var seen = new Dictionary<int, int>();       // value -> index
    for (int i = 0; i < nums.Length; i++)
    {
        int need = target - nums[i];
        if (seen.TryGetValue(need, out var j))
            return new[] { j, i };
        seen[nums[i]] = i;
    }
    return Array.Empty<int>();
}

Console.WriteLine(string.Join(",", TwoSum(new[] { 2, 7, 11, 15 }, 9)));   // 0,1
```

```python
def two_sum(nums, target):
    seen = {}                      # value -> index
    for i, x in enumerate(nums):
        need = target - x
        if need in seen:
            return [seen[need], i]
        seen[x] = i
    return []

print(two_sum([2, 7, 11, 15], 9))   # [0, 1]
```

```typescript
function twoSum(nums: number[], target: number): number[] {
  const seen = new Map<number, number>();   // value -> index
  for (let i = 0; i < nums.length; i++) {
    const need = target - nums[i];
    if (seen.has(need)) return [seen.get(need)!, i];
    seen.set(nums[i], i);
  }
  return [];
}

console.log(twoSum([2, 7, 11, 15], 9));   // [0, 1]
```

```cpp
#include <unordered_map>
#include <vector>

std::vector<int> twoSum(const std::vector<int>& nums, int target) {
    std::unordered_map<int, int> seen;        // value -> index
    for (int i = 0; i < (int)nums.size(); i++) {
        int need = target - nums[i];
        auto it = seen.find(need);
        if (it != seen.end()) return {it->second, i};
        seen[nums[i]] = i;
    }
    return {};
}

// twoSum({2, 7, 11, 15}, 9) -> {0, 1}
```

### 2.3 Đếm tần suất (frequency count)

Đếm số lần xuất hiện của mỗi giá trị, rồi lấy phần tử nhiều nhất.

```csharp
static (int Value, int Count) TopFrequency(int[] nums)
{
    var count = new Dictionary<int, int>();
    foreach (var x in nums)
        count[x] = count.GetValueOrDefault(x) + 1;   // {số: số_lần_xuất_hiện}

    var top = count.OrderByDescending(kv => kv.Value).First();
    return (top.Key, top.Value);
}

var (value, times) = TopFrequency(new[] { 1, 1, 2, 3, 3, 3 });
Console.WriteLine($"({value}, {times})");   // (3, 3)
```

```python
from collections import Counter

def top_frequency(nums):
    count = Counter(nums)          # {số: số_lần_xuất_hiện}
    return count.most_common(1)[0] # (giá trị, số lần)

print(top_frequency([1, 1, 2, 3, 3, 3]))   # (3, 3)
```

```typescript
function topFrequency(nums: number[]): [number, number] {
  const count = new Map<number, number>();
  for (const x of nums) count.set(x, (count.get(x) ?? 0) + 1); // {số: số_lần}

  let best: [number, number] = [0, -1];
  for (const [value, times] of count)
    if (times > best[1]) best = [value, times];
  return best;
}

console.log(topFrequency([1, 1, 2, 3, 3, 3]));   // [3, 3]
```

```cpp
#include <unordered_map>
#include <vector>
#include <utility>

std::pair<int, int> topFrequency(const std::vector<int>& nums) {
    std::unordered_map<int, int> count;
    for (int x : nums) count[x]++;               // {số: số_lần_xuất_hiện}

    std::pair<int, int> best{0, -1};
    for (const auto& [value, times] : count)
        if (times > best.second) best = {value, times};
    return best;                                 // (giá trị, số lần)
}

// topFrequency({1, 1, 2, 3, 3, 3}) -> {3, 3}
```

### 2.4 Nhóm theo khóa (group by) — ví dụ Group Anagrams

Dùng key được chuẩn hóa (ví dụ chuỗi đã sắp xếp) để gom các phần tử "giống nhau".

```csharp
static List<List<string>> GroupAnagrams(string[] words)
{
    var groups = new Dictionary<string, List<string>>();
    foreach (var w in words)
    {
        var chars = w.ToCharArray();
        Array.Sort(chars);
        var key = new string(chars);             // "eat","tea","ate" -> "aet"
        if (!groups.ContainsKey(key)) groups[key] = new List<string>();
        groups[key].Add(w);
    }
    return groups.Values.ToList();
}

// GroupAnagrams(["eat","tea","tan","ate","nat","bat"])
// -> [[eat, tea, ate], [tan, nat], [bat]]
```

```python
from collections import defaultdict

def group_anagrams(words):
    groups = defaultdict(list)
    for w in words:
        key = "".join(sorted(w))   # "eat","tea","ate" -> "aet"
        groups[key].append(w)
    return list(groups.values())

print(group_anagrams(["eat", "tea", "tan", "ate", "nat", "bat"]))
# [['eat','tea','ate'], ['tan','nat'], ['bat']]
```

```typescript
function groupAnagrams(words: string[]): string[][] {
  const groups = new Map<string, string[]>();
  for (const w of words) {
    const key = [...w].sort().join("");   // "eat","tea","ate" -> "aet"
    if (!groups.has(key)) groups.set(key, []);
    groups.get(key)!.push(w);
  }
  return [...groups.values()];
}

// groupAnagrams(["eat","tea","tan","ate","nat","bat"])
// -> [["eat","tea","ate"], ["tan","nat"], ["bat"]]
```

```cpp
#include <unordered_map>
#include <vector>
#include <string>
#include <algorithm>

std::vector<std::vector<std::string>>
groupAnagrams(const std::vector<std::string>& words) {
    std::unordered_map<std::string, std::vector<std::string>> groups;
    for (const auto& w : words) {
        std::string key = w;
        std::sort(key.begin(), key.end());   // "eat","tea","ate" -> "aet"
        groups[key].push_back(w);
    }
    std::vector<std::vector<std::string>> result;
    for (auto& [_, group] : groups) result.push_back(group);
    return result;
}

// groupAnagrams({"eat","tea","tan","ate","nat","bat"})
// -> {{"eat","tea","ate"}, {"tan","nat"}, {"bat"}}
```

---

## 3. Hash Implementation — Tự viết một Hash Table

Để hiểu rõ cách hoạt động, dưới đây là bản hiện thực **chaining** đơn giản với tự động resize.
Bản C# dùng làm chuẩn; các ngôn ngữ khác lặp lại cùng logic.

### Cấu trúc dữ liệu

HashMap chỉ có 3 thành phần trạng thái:

- `_buckets` — mảng các "ngăn"; **mỗi ngăn là một list** các cặp `(key, value)` (đây chính là *chaining*).
- `_capacity` — số ngăn hiện có (độ dài của `_buckets`).
- `_size` — tổng số cặp đang lưu (để tính load factor).

### Từng thao tác chạy thế nào

1. **`Index(key)` — băm ra vị trí ngăn.**
   Gọi `key.GetHashCode()` để biến key thành số nguyên, cắt dấu (`& 0x7FFFFFFF` để bỏ số âm),
   rồi `% _capacity` để ép về khoảng `[0, _capacity)`. Đây là bước cho ra O(1): đi thẳng tới ngăn, không duyệt.

2. **`Put(key, value)` — thêm hoặc cập nhật.**
   Tìm đúng ngăn, **duyệt list trong ngăn đó** so sánh `key`:
   - Nếu key đã có → ghi đè value (không tăng `_size`).
   - Nếu chưa có → thêm cặp mới vào cuối list, `_size++`.
   Sau khi thêm, kiểm tra `load factor = _size / _capacity`. Vượt `0.75` thì gọi `Resize`.

3. **`Get(key)` — tra cứu.** Băm tới ngăn, duyệt list ngăn đó, khớp `key` thì trả `value`; không có thì trả mặc định.

4. **`Remove(key)` — xóa.** Băm tới ngăn, tìm cặp có `key` rồi lấy ra khỏi list, `_size--`.

5. **`Resize(newCapacity)` — nới rộng + rehash.**
   Cấp một mảng ngăn mới lớn hơn (thường **gấp đôi**), đặt `_size = 0`, rồi **`Put` lại từng cặp cũ**.
   Phải băm lại vì `% _capacity` đổi khi `_capacity` đổi → vị trí ngăn của mỗi key cũng đổi.

> **Vì sao vẫn là O(1) trung bình?** Nếu hàm băm rải key đều, mỗi ngăn chỉ giữ vài phần tử → vòng lặp
> "duyệt list trong ngăn" gần như hằng số. `Resize` tốn O(n) nhưng hiếm khi xảy ra, chia đều ra nhiều lần
> `Put` nên **amortized O(1)**. Trường hợp xấu nhất (mọi key vào cùng 1 ngăn) thì list dài ra → O(n).

```csharp
class HashMap<TKey, TValue>
{
    private int _capacity = 8;
    private int _size = 0;
    private List<(TKey Key, TValue Value)>[] _buckets;   // mỗi bucket là 1 list các cặp (k, v)

    public HashMap() => _buckets = NewBuckets(_capacity);

    private static List<(TKey, TValue)>[] NewBuckets(int n)
    {
        var b = new List<(TKey, TValue)>[n];
        for (int i = 0; i < n; i++) b[i] = new List<(TKey, TValue)>();
        return b;
    }

    private int Index(TKey key) =>
        (key.GetHashCode() & 0x7FFFFFFF) % _capacity;    // băm -> vị trí bucket

    public void Put(TKey key, TValue value)
    {
        var bucket = _buckets[Index(key)];
        for (int i = 0; i < bucket.Count; i++)
            if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
            {
                bucket[i] = (key, value);                // key đã tồn tại -> cập nhật
                return;
            }
        bucket.Add((key, value));                        // key mới
        _size++;
        if ((double)_size / _capacity > 0.75)            // load factor cao -> resize
            Resize(_capacity * 2);
    }

    public TValue Get(TKey key, TValue defaultValue = default)
    {
        foreach (var (k, v) in _buckets[Index(key)])
            if (EqualityComparer<TKey>.Default.Equals(k, key))
                return v;
        return defaultValue;
    }

    public bool Remove(TKey key)
    {
        var bucket = _buckets[Index(key)];
        for (int i = 0; i < bucket.Count; i++)
            if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
            {
                bucket.RemoveAt(i);
                _size--;
                return true;
            }
        return false;
    }

    private void Resize(int newCapacity)
    {
        var old = _buckets;
        _capacity = newCapacity;
        _buckets = NewBuckets(newCapacity);
        _size = 0;
        foreach (var bucket in old)                      // rehash toàn bộ
            foreach (var (k, v) in bucket)
                Put(k, v);
    }

    public bool Contains(TKey key)
    {
        foreach (var (k, _) in _buckets[Index(key)])
            if (EqualityComparer<TKey>.Default.Equals(k, key))
                return true;
        return false;
    }

    public int Count => _size;
}

var m = new HashMap<string, int>();
m.Put("cat", 3);
m.Put("dog", 5);
m.Put("cat", 10);                       // cập nhật
Console.WriteLine(m.Get("cat"));        // 10
Console.WriteLine(m.Contains("dog"));   // True
m.Remove("dog");
Console.WriteLine(m.Get("dog", -1));    // -1
Console.WriteLine(m.Count);             // 1
```

```python
class HashMap:
    def __init__(self, capacity=8):
        self._capacity = capacity
        self._size = 0
        self._buckets = [[] for _ in range(capacity)]   # mỗi bucket là 1 list các cặp (k, v)

    def _index(self, key):
        return hash(key) % self._capacity               # băm -> vị trí bucket

    def put(self, key, value):
        idx = self._index(key)
        bucket = self._buckets[idx]
        for i, (k, _) in enumerate(bucket):
            if k == key:                                # key đã tồn tại -> cập nhật
                bucket[i] = (key, value)
                return
        bucket.append((key, value))                     # key mới
        self._size += 1
        if self._size / self._capacity > 0.75:          # load factor cao -> resize
            self._resize(self._capacity * 2)

    def get(self, key, default=None):
        bucket = self._buckets[self._index(key)]
        for k, v in bucket:
            if k == key:
                return v
        return default

    def remove(self, key):
        bucket = self._buckets[self._index(key)]
        for i, (k, _) in enumerate(bucket):
            if k == key:
                bucket.pop(i)
                self._size -= 1
                return True
        return False

    def _resize(self, new_capacity):
        old = self._buckets
        self._capacity = new_capacity
        self._buckets = [[] for _ in range(new_capacity)]
        self._size = 0
        for bucket in old:                              # rehash toàn bộ
            for k, v in bucket:
                self.put(k, v)

    def __contains__(self, key):
        bucket = self._buckets[self._index(key)]
        return any(k == key for k, _ in bucket)

    def __len__(self):
        return self._size


m = HashMap()
m.put("cat", 3)
m.put("dog", 5)
m.put("cat", 10)          # cập nhật
print(m.get("cat"))       # 10
print("dog" in m)         # True
m.remove("dog")
print(m.get("dog", -1))   # -1
print(len(m))             # 1
```

```typescript
class HashMap<K, V> {
  private capacity = 8;
  private size = 0;
  private buckets: [K, V][][] = HashMap.newBuckets(this.capacity);

  private static newBuckets<K, V>(n: number): [K, V][][] {
    return Array.from({ length: n }, () => []);   // mỗi bucket là 1 mảng các cặp (k, v)
  }

  private index(key: K): number {
    const s = String(key);
    let h = 0;
    for (let i = 0; i < s.length; i++) h = (h * 31 + s.charCodeAt(i)) | 0;
    return Math.abs(h) % this.capacity;           // băm -> vị trí bucket
  }

  put(key: K, value: V): void {
    const bucket = this.buckets[this.index(key)];
    for (let i = 0; i < bucket.length; i++)
      if (bucket[i][0] === key) {                 // key đã tồn tại -> cập nhật
        bucket[i] = [key, value];
        return;
      }
    bucket.push([key, value]);                    // key mới
    this.size++;
    if (this.size / this.capacity > 0.75)         // load factor cao -> resize
      this.resize(this.capacity * 2);
  }

  get(key: K, defaultValue?: V): V | undefined {
    for (const [k, v] of this.buckets[this.index(key)])
      if (k === key) return v;
    return defaultValue;
  }

  remove(key: K): boolean {
    const bucket = this.buckets[this.index(key)];
    for (let i = 0; i < bucket.length; i++)
      if (bucket[i][0] === key) {
        bucket.splice(i, 1);
        this.size--;
        return true;
      }
    return false;
  }

  private resize(newCapacity: number): void {
    const old = this.buckets;
    this.capacity = newCapacity;
    this.buckets = HashMap.newBuckets(newCapacity);
    this.size = 0;
    for (const bucket of old)                     // rehash toàn bộ
      for (const [k, v] of bucket) this.put(k, v);
  }

  has(key: K): boolean {
    return this.buckets[this.index(key)].some(([k]) => k === key);
  }

  get length(): number {
    return this.size;
  }
}

const m = new HashMap<string, number>();
m.put("cat", 3);
m.put("dog", 5);
m.put("cat", 10);              // cập nhật
console.log(m.get("cat"));     // 10
console.log(m.has("dog"));     // true
m.remove("dog");
console.log(m.get("dog", -1)); // -1
console.log(m.length);         // 1
```

```cpp
#include <vector>
#include <list>
#include <utility>
#include <functional>

template <typename K, typename V>
class HashMap {
    int _capacity = 8;
    int _size = 0;
    std::vector<std::list<std::pair<K, V>>> _buckets;   // mỗi bucket là 1 list các cặp (k, v)

    int index(const K& key) const {
        return std::hash<K>{}(key) % _capacity;         // băm -> vị trí bucket
    }

    void resize(int newCapacity) {
        auto old = std::move(_buckets);
        _capacity = newCapacity;
        _buckets.assign(newCapacity, {});
        _size = 0;
        for (auto& bucket : old)                        // rehash toàn bộ
            for (auto& kv : bucket) put(kv.first, kv.second);
    }

public:
    HashMap() : _buckets(_capacity) {}

    void put(const K& key, const V& value) {
        auto& bucket = _buckets[index(key)];
        for (auto& kv : bucket)
            if (kv.first == key) {                       // key đã tồn tại -> cập nhật
                kv.second = value;
                return;
            }
        bucket.push_back({key, value});                  // key mới
        _size++;
        if ((double)_size / _capacity > 0.75)            // load factor cao -> resize
            resize(_capacity * 2);
    }

    V get(const K& key, const V& defaultValue = V{}) const {
        for (const auto& kv : _buckets[index(key)])
            if (kv.first == key) return kv.second;
        return defaultValue;
    }

    bool remove(const K& key) {
        auto& bucket = _buckets[index(key)];
        for (auto it = bucket.begin(); it != bucket.end(); ++it)
            if (it->first == key) {
                bucket.erase(it);
                _size--;
                return true;
            }
        return false;
    }

    bool contains(const K& key) const {
        for (const auto& kv : _buckets[index(key)])
            if (kv.first == key) return true;
        return false;
    }

    int size() const { return _size; }
};

// HashMap<std::string, int> m;
// m.put("cat", 3); m.put("dog", 5); m.put("cat", 10);  // cập nhật
// m.get("cat")      -> 10
// m.contains("dog") -> true
// m.remove("dog");
// m.get("dog", -1)  -> -1
// m.size()          -> 1
```

**Những điểm cần nhớ trong bản hiện thực trên:**
- Hàm băm quyết định phân bố. Hàm băm tốt → key rải đều → chuỗi ngắn → O(1).
- Resize + rehash giữ load factor thấp; đây là chi phí thỉnh thoảng nhưng amortized vẫn O(1).
- Trong bucket vẫn phải so sánh key (`k == key`) để xử lý đụng độ.

---

## Tóm tắt

| Chủ đề | Ý chính | Điểm mạnh |
|--------|---------|-----------|
| Hash Table | Băm key → vị trí | Thêm/tìm/xóa O(1) trung bình |
| Hash Usage | set/dict để tra cứu nhanh | Hạ O(n²) → O(n) |
| Hash Implementation | Bucket + chaining + resize | Hiểu bản chất O(1) |
