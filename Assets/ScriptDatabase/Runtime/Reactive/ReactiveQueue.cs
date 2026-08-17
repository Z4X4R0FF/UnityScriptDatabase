namespace Game.Reactive
{
    using System.Collections;
    using System.Collections.Generic;
    using R3;

    /// <summary>
    /// FIFO queue that publishes its size as an observable value.
    /// See <see cref="ReactiveList{T}"/> for the list counterpart.
    /// </summary>
    public class ReactiveQueue<T> : IEnumerable<T>
    {
        private readonly Queue<T> _queue = new();
        private readonly ReactiveProperty<int> _count = new(0);

        public ReadOnlyReactiveProperty<int> Count => _count;

        public void Enqueue(T item)
        {
            _queue.Enqueue(item);
            _count.Value = _queue.Count;
        }

        public T Dequeue()
        {
            T item = _queue.Dequeue();
            _count.Value = _queue.Count;

            return item;
        }

        public bool TryDequeue(out T item)
        {
            if (_queue.Count == 0)
            {
                item = default;
                return false;
            }

            item = Dequeue();
            return true;
        }

        public T Peek() => _queue.Peek();

        public void Clear()
        {
            _queue.Clear();
            _count.Value = 0;
        }

        public Queue<T>.Enumerator GetEnumerator() => _queue.GetEnumerator();

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => _queue.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _queue.GetEnumerator();
    }
}
