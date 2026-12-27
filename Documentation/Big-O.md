# Iron Caravan — Sprint 1: Big-O Analysis

## Notation

* `n`: number of stored elements.
* `c`: current backing array capacity.
* `k`: initial capacity.

## ArrayStack<T>

An array-backed generic LIFO (Last In, First Out) stack with capacity doubling.

|Operation|Time complexity|Explanation|
|-|-|-|
|Constructor|O(k)|Allocates and initializes an array of capacity k.|
|Push|O(1) amortized; O(n) worst case|Inserts directly unless resizing requires copying all elements.|
|Pop|O(1)|Removes the last element and clears its slot.|
|Peek|O(1)|Reads the last element directly.|
|Count|O(1)|Returns the stored element count.|
|Clear|O(n)|Clears the occupied portion of the array.|
|TryPop|O(1)|Checks whether the stack is empty and calls Pop when possible.|

## RingQueue<T>

An array-backed generic FIFO (First In, First Out) circular queue using head and tail indices, modulo arithmetic, and capacity doubling. This implements the circular-buffer behavior described as RingQueue in the project brief; the current class name is RingQueue.

|Operation|Time complexity|Explanation|
|-|-|-|
|Constructor|O(k)|Allocates and initializes an array of capacity k.|
|Enqueue|O(1) amortized; O(n) worst case|Inserts at the tail; resizing copies elements in FIFO order.|
|Dequeue|O(1)|Removes the head element and advances the head index without shifting elements.|
|Peek|O(1)|Reads the head element directly.|
|Count|O(1)|Returns the stored element count.|
|Clear|O(c)|Clears the entire backing array and resets indices and count.|
|TryDequeue|O(1)|Checks whether the queue is empty and calls Dequeue when possible.|

## Space Complexity and Allocations

Both collections use O(c) backing storage. Ordinary operations require O(1) auxiliary space; resizing requires O(n) temporary additional storage. Capacity doubling gives amortized O(1) insertion over a sequence of insertions. Neither collection automatically shrinks its backing array.

Normal successful operations without resizing do not explicitly allocate managed objects. Constructors and resizing allocate arrays, and invalid-operation exceptions may allocate. Preallocate sufficient capacity before gameplay to avoid resizing in performance-critical loops. Zero GC during gameplay must be verified through profiling, not inferred solely from complexity analysis.

## Locomotive Movement

LocomotiveController.Update performs a constant number of vector and transform operations per frame: O(1) time and O(1) auxiliary space. The current prototype moves along the negative Z axis; curved-track following is not yet implemented.

## Validation

* EditMode tests: 22 passed (10 stack tests and 12 queue tests), 0 failed.
* Profiler: LocomotiveController.Update showed 0 B GC Alloc in the inspected frame. The overall capture contained allocations, so zero allocation across all gameplay frames has not yet been established.

## Entegrasyon dalı

Önceki ölçümler Sprint 1 prototipine aittir. Yeni vadi sahnesinde Game.Runtime, Game.Simulation ve Game.Collections katmanlarını kullanır. Simülasyon ve koleksiyonlar UnityEngine bağımlılığı taşımaz.

| İşlem | Süre | Ek alan ve gerekçe |
|---|---|---|
| Bilinen düğümden sonra ekleme / çıkarma | O(1) | Bağlar değiştirilir. Yeni düğüm yalnızca satın alırken üretilir. |
| SplitAfter / Concat | O(m) / O(1) | Kopan m düğüm sayılır. Önceden ayrılmış boş liste tekrar kullanılır. |
| Ters çevirme / Auto-Arrange | O(n) / O(n log n) | Bağlar ters çevrilir veya bağlı liste Merge Sort ile birleştirilir. Sıralamanın çağrı yığını O(log n). |
| Hat üzerinde takip | O(w log p) | w vagon için p örnekli CSV'de ikili arama. O(w+p) başlangıç belleği. |
| Yolcu ve telgraf | amortize O(1) | İptal edilen biletler bir kez atlanır. VIP için sabit sıralı heap O(log n). |
| Menü ve havuz | amortize O(1) | ArrayStack kullanılır. Nesne havuzu önceden doldurulur. |
| Komut | amortize O(1) | Geri al ve yinele sabit maliyetlidir. Yeni komutta r adet redo kaydını temizlemek O(r). |
| Zaman pusulası | O(1) kayıt ve okuma | 500 sabit struct. Olay sınırı geçilirse takvim yeniden kurulur, O(e log e). Kopma değişirse bağlantılar geri yüklenir. |
| Envanter | O(n) tek ekleme | Sıralı dizinin sonuna eklenen tek öğe Insertion Sort ile yerine kayar. Genel kötü durum O(n²). |
| Pazar | O(n log n) | Merge Sort kararlı, eşit anahtarlar önceki sıralamayı korur. Geçici alan O(n). |
| Yerel sıralama | ortalama O(n log n), kötü O(n²) | Hybrid Quick Sort, küçük aralıkta Insertion Sort, küçük tarafı önce işleyerek O(log n) çağrı yığını. |
| Auto-Load | ortalama O(n log n) seçim | Oranla azalan sıralama ve açgözlü seçim. En iyi toplam değer garantisi yok. Stok arama ve tek tek envantere işleme ile bütün düğmenin maliyeti O(n²). |
| En kârlı k teklif | O(n log k) | HeapPartialSort yalnız k sonucu tutar. Hat-yük tekliflerinin giriş dizisi O(n), k=5. |
| BFS | O(V+E) | Kuyruk, ziyaret dizisi ve öncüller O(V). Ağırlık kullanmaz. |
| Dijkstra | O((V+E) log V) | Negatif olmayan kenarlar, MinHeap ve DecreaseKey. Çalışma alanı O(V). StationGraph önceden ayrılan O(V × azami çıkış) yuva kullanır. |

İstasyon ve pazar menülerinde tek seferlik dizi ve metin üretimi vardır. Simülasyon çekirdeğiyle arayüzün bellek ölçümleri birbirinden ayrıdır.
