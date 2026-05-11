using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260511_InterfacesDemo
{
    public class DoubleContainer: IContainer<double>
    {
        private double[] _items;
        private int _count;

        public DoubleContainer(int capacity)
        {
            _items = new double[capacity];
            _count = 0;
        }

        public double this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException();
                }
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException();
                }
                _items[index] = value;
            }
        }

        //public int Count => _count;
        public int Count
        {
            get
            {
                return _count;
            }
        }

        public void Add(double item)
        {
            if (_count >= _items.Length)
            {
                throw new InvalidOperationException("Container is full");
            }
            _items[_count++] = item;
        }
    }
}
