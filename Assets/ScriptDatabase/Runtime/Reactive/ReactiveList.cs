namespace Game.Reactive
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using R3;

    /// <summary>
    /// A list that publishes its size as an observable value. Useful when UI has to react to
    /// "how many items do I own" without the owner raising events by hand.
    /// </summary>
    /// <remarks>
    /// Only the size is observable — per-item change notifications are out of scope, use
    /// ObservableCollections for that. The list itself is serializable; the observable is
    /// rebuilt on deserialization.
    /// </remarks>
    [Serializable]
    public class ReactiveList<T> : IEnumerable<T>, ISerializable
    {
        private readonly List<T> _list;

        [NonSerialized]
        private ReactiveProperty<int> _count;

        public ReactiveList()
        {
            _list = new List<T>();
            _count = new ReactiveProperty<int>(0);
        }

        public ReactiveList(IEnumerable<T> source)
        {
            _list = new List<T>(source);
            _count = new ReactiveProperty<int>(_list.Count);
        }

        /// <summary>Deserialization constructor. The observable is not persisted, it is rebuilt here.</summary>
        protected ReactiveList(SerializationInfo info, StreamingContext context)
        {
            _list = (List<T>)info.GetValue(nameof(_list), typeof(List<T>)) ?? new List<T>();
            _count = new ReactiveProperty<int>(_list.Count);
        }

        public ReadOnlyReactiveProperty<int> Count => CountProperty;

        public IReadOnlyList<T> Items => _list;

        public T this[int index] => _list[index];

        private ReactiveProperty<int> CountProperty => _count ??= new ReactiveProperty<int>(_list.Count);

        public void Add(T item)
        {
            _list.Add(item);
            SyncCount();
        }

        public void AddRange(IEnumerable<T> collection)
        {
            _list.AddRange(collection);
            SyncCount();
        }

        public bool Remove(T item)
        {
            if (!_list.Remove(item))
                return false;

            SyncCount();
            return true;
        }

        public void RemoveAt(int index)
        {
            _list.RemoveAt(index);
            SyncCount();
        }

        public void Clear()
        {
            _list.Clear();
            SyncCount();
        }

        public int IndexOf(T item) => _list.IndexOf(item);

        public bool Contains(T item) => _list.Contains(item);

        public T ElementAt(int index) => _list[index];

        public List<T>.Enumerator GetEnumerator() => _list.GetEnumerator();

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => _list.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _list.GetEnumerator();

        void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) =>
            info.AddValue(nameof(_list), _list, typeof(List<T>));

        private void SyncCount() => CountProperty.Value = _list.Count;
    }
}
