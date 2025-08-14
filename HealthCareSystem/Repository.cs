#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystem
{
    public class Repository<T> where T : class
    {
        private readonly List<T> _items = new();

        public void Add(T item) => _items.Add(item);

        public List<T> GetAll() => new List<T>(_items);

        public T? GetById(Func<T, bool> predicate) => _items.FirstOrDefault(predicate);

        public bool Remove(Func<T, bool> predicate)
        {
            var match = _items.FirstOrDefault(predicate);
            if (match is null) return false;
            _items.Remove(match);
            return true;
        }

        public IEnumerable<TResult> Select<TResult>(Func<T, TResult> selector) => _items.Select(selector);

        public List<T> Find(Func<T, bool> predicate) => _items.Where(predicate).ToList();
    }
}
