using System;
using System.Collections.Generic;

namespace InventorySystem
{
    public class Repository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T Find(Predicate<T> predicate)
        {
            return items.Find(predicate);
        }
    }
}