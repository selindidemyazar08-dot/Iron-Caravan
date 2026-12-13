# Iron Caravan — Sprint 1: Big-O Analysis

## Notation
- `n`: number of stored elements.
- `c`: current backing array capacity.
- `k`: initial capacity.

## ArrayStack<T>

An array-backed generic LIFO (Last In, First Out) stack with capacity doubling.

| Operation | Time complexity | Explanation |
|---|---|---|
| Constructor | O(k) | Allocates and initializes an array of capacity k. |
| Push | O(1) amortized; O(n) worst case | Inserts directly unless resizing requires copying all elements. |
| Pop | O(1) | Removes the last element and clears its slot. |
| Peek | O(1) | Reads the last element directly. |
| Count | O(1) | Returns the stored element count. |
| Clear | O(n) | Clears the occupied portion of the array. |
| TryPop | O(1) | Checks whether the stack is empty and calls Pop when possible. |

## ArrayQueue<T>

An array-backed generic FIFO (First In, First Out) circular queue using head and tail indices, modulo arithmetic, and capacity doubling. This implements the circular-buffer behavior described as RingQueue in the project brief; the current class name is ArrayQueue.

| Operation | Time complexity | Explanation |
|---|---|---|
| Constructor | O(k) | Allocates and initializes an array of capacity k. |
| Enqueue | O(1) amortized; O(n) worst case | Inserts at the tail; resizing copies elements in FIFO order. |
| Dequeue | O(1) | Removes the head element and advances the head index without shifting elements. |
| Peek | O(1) | Reads the head element directly. |
| Count | O(1) | Returns the stored element count. |
| Clear | O(c) | Clears the entire backing array and resets indices and count. |
| TryDequeue | O(1) | Checks whether the queue is empty and calls Dequeue when possible. |

## Space Complexity and Allocations

Both collections use O(c) backing storage. Ordinary operations require O(1) auxiliary space; resizing requires O(n) temporary additional storage. Capacity doubling gives amortized O(1) insertion over a sequence of insertions. Neither collection automatically shrinks its backing array.

Normal successful operations without resizing do not explicitly allocate managed objects. Constructors and resizing allocate arrays, and invalid-operation exceptions may allocate. Preallocate sufficient capacity before gameplay to avoid resizing in performance-critical loops. Zero GC during gameplay must be verified through profiling, not inferred solely from complexity analysis.

## Locomotive Movement

LocomotiveController.Update performs a constant number of vector and transform operations per frame: O(1) time and O(1) auxiliary space. The current prototype moves along the negative Z axis; curved-track following is not yet implemented.

## Validation

- EditMode tests: 22 passed (10 stack tests and 12 queue tests), 0 failed.
- Profiler: LocomotiveController.Update showed 0 B GC Alloc in the inspected frame. The overall capture contained allocations, so zero allocation across all gameplay frames has not yet been established.
