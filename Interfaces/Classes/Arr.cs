using Interfaces.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Classes
{
    internal class Arr<T> : ICache<T>
    {
        private T[] array;

        public Arr() {
            array = new T[10];
        }

        public Arr(int size) { 
            array = new T[size];
        }

        public T Get(int index)
        {
            return array[index];
        }

        public bool Exist(T value)
        {
            for (int i = 0; i < array.Length; i++) {
                if (Equals(array[i], value))
                {
                    return true;
                }
            }
            return false;
        }

        public void Set(int index, T value)
        {
            array[index] = value;
        }

        public override string ToString()
        {
            string result = string.Empty;

            foreach (var item in array) {
                result += $"{item} ";
            }

            return result;
        }
    }
}
