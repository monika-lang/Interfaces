using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Interfaces
{
    internal interface ICache<T>
    {
        T Get(int index);

        void Set(int index, T value);

        bool Exist(T value);
    }
}
