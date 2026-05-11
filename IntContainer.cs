using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260511_InterfacesDemo
{
    public class IntContainer : IContainer<int>
    {
        private int[] _items = new int[] { 12, -2, 34, -561 };

        public int Count
        {
            get
            {
                return _items.Length; 
            }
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
        //}
    }
}
