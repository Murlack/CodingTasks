using System;
using System.Collections.Generic;
using System.Text;

namespace Task_36
{
    internal class SimpleList<T> where T : class, new()
    {
        private T[] _items;
        public int Count { 
            get; 
            set;
        }
        public SimpleList(T[] items)
        {
            _items = items;
            Count = 0;
        }
        public SimpleList()
        {
            _items = new T[10];
            Count = 0;
        }
        public void Add(T item)
        {
            try {
                if (Count >= _items.Length)
                    throw new SimpleListException();
                _items[Count++] = item;
            }
            catch (SimpleListException ex){}
        }
        public T CreateAndAdd()
        {
            T newItem = new T();
            Add(newItem);

            return newItem;
        }
    }
}
