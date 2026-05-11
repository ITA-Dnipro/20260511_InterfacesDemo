using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260511_InterfacesDemo
{
    public struct MyContainer: IContainer<int>
    {
        private int[] _items;
        private int _count;

        public MyContainer(int capacity)
        {
            _items = new int[capacity];
            _count = 0;
        }

        public int Count
        {
            get
            {
                return _count;
            }
        }

        public void Add(int item)
        {
            if (_count >= _items.Length)
            {
                Console.WriteLine("Container is full");

                return;
            }

            _items[_count++] = item;
            //_count++;
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                {
                    Console.WriteLine("Wrong index");

                    return 0;
                }

                return _items[index];
            }
            set
            {
                if (index < 0 || index >= Count)
                {
                    Console.WriteLine("Wrong index");

                    return;
                }

                _items[index] = value;
            }
        }

        //public int GetItem(int index)
        //{
        //    if (index < 0 || index >= Count)
        //    {
        //        Console.WriteLine("Wrong index");
        //        return 0;
        //    }
        //    return _items[index];
        //}

        //public void SetItem(int index, int value)
        //{
        //    if (index < 0 || index >= Count)
        //    {
        //        Console.WriteLine("Wrong index");
        //        return;
        //    }
        //    _items[index] = value;
       // }
    }
}
