using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260511_InterfacesDemo
{
    public interface IContainer<T>
    {
        T this[int index] { get; set; }
        //int GetItem(int index);
        //void SetItem(int index, int value);
        int Count { get; }

    }
}
