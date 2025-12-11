using Interfaces.Classes;
using Interfaces.Entities;

namespace Interfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Censor censor = new Censor();

            UpperText upper = new UpperText(); 

            InverseString inverse = new InverseString();

            RandomColors rand = new RandomColors();

            string text = "Hello I like pizza, banana and orange!";

            censor.Process(text);

            upper.Process(text);

            inverse.Process(text);

            rand.Process(text);

            MyCollection<int> collection = new MyCollection<int>();

            CommandManager manager = new CommandManager();

            manager.ExecuteCommand(new AddCommand<int>(collection, 20));
            manager.ExecuteCommand(new AddCommand<int>(collection, 10));
            manager.ExecuteCommand(new RemoveCommand<int>(collection, 10));
            manager.ExecuteCommand(new AddCommand<int>(collection, 10));

            Console.WriteLine(collection);

            manager.Undo();

            Console.WriteLine(collection);

            manager.Undo();

            Console.WriteLine(collection);

            manager.Undo();

            Console.WriteLine(collection);


            Arr<int> arr = new Arr<int>(20);

            for (int i = 0; i < 20; i++) {
                arr.Set(i, i + 1);
            }

            Console.WriteLine(arr);

            Console.WriteLine(arr.Get(5));

            Console.WriteLine($"The number 5 exists in the array: {arr.Exist(5)}");

            Arr<int> temp = new Arr<int>(20);

            ArrayCache cache = new ArrayCache(temp);

            cache.SlowFunction(7, 4);

            Console.WriteLine(temp.Get(7));
            Console.WriteLine(cache.SlowFunction(7, 4));

            StudentJournal journal = new StudentJournal();

            Console.WriteLine(journal[2].ToJson());

            Console.WriteLine();

            Console.WriteLine(journal.ToJson());
        }
    }
}
