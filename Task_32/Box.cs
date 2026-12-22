using System;
using System.Collections.Generic;
using System.Text;

namespace Task_32
{
    internal class Box<T>
    {
        private T _item;
        public bool IsFull;

        public Box(T item)
        {
            _item = item;
            IsFull = true;
        }
        public Box()
        {
            IsFull = false;
        }
        public void Put(T item)
        {
            try
            {
                if (IsFull)
                    throw new BoxException(true);
                Console.WriteLine("вы положили");
                _item = item;
                IsFull = true;
            }
            catch (BoxException ex) { }
        }
        public T Take()
        {
            try
            {
                if (!IsFull)
                    throw new BoxException(false);
                Console.WriteLine("вы забрали");
                IsFull = false;
                return _item;
            }
            catch (BoxException ex) { return default; }
        }
    }
}
