using Interfaces.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Classes
{
    internal class ArrayCache
    {
        private ICache<int> cache;

        public ArrayCache(ICache<int> _cache)
        {
            cache = _cache;
        }

        public int SlowFunction(int index, int b)
        {

            if (cache.Exist(index*b))
            {
                return index * b;
            }

            int result = index * b;

            cache.Set(index, result);

            return result;



        }

    }
}
