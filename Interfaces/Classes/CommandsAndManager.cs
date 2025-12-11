using Interfaces.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Classes
{
	class AddCommand<T> : ICommand
	{
		private MyCollection<T> collection;
		private T item;

		public AddCommand(MyCollection<T> collection, T item)
		{
			this.collection = collection;
			this.item = item;
		}

		public void Execute()
		{
			collection.Add(item);
		}

		public void Undo()
		{
			collection.Remove(item);
		}
	}

	class RemoveCommand<T> : ICommand
	{
		private MyCollection<T> collection;
		private T item;

		public RemoveCommand(MyCollection<T> collection, T item)
		{
			this.collection = collection;
			this.item = item;
		}

		public void Execute()
		{
			collection.Remove(item);
		}

		public void Undo()
		{
			collection.Add(item);
		}
	}

    class CommandManager
    {
        private Stack<ICommand> history = new Stack<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            history.Push(command);
        }

        public void Undo()
        {
            if (history.Count > 0)
            {
                ICommand lastCommand = history.Pop();
                lastCommand.Undo();
            }
        }
    }
}
