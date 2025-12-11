using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Classes
{
	internal class MyCollection<T>
	{
		private List<T> list = new List<T>();

		public void Add(T item)
		{
			list.Add(item);
		}

		public void Remove(T item) { 
			list.Remove(item);
		}

		public override string ToString()
		{
			string result = string.Empty;

			foreach (T item in list) {
				result += $"{item} ";
			}

			return result;
		}
	}
}
