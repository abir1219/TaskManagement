using System;

namespace TaskManagement.Services
{
    public class Repository<T> where T : class
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T item)
        {
            ArgumentNullException.ThrowIfNull(item);

            _items.Add(item);
        }

        public IEnumerable<T> GetAllTasks()
        {
            return _items.AsReadOnly();
        }

        public Remove(T item)
        {
            if (item == null) return;
            return _items.Remove(item);
        }

        public IEnumerable<R> Find(Func<T, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return _items.Where(predicate);
        }

        public int Count => _items.Count;

    }
}