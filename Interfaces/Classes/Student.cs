using Interfaces.Interfaces;
using Interfaces.MyInterface;


namespace Interfaces.Entities
{
    internal class Student : IPrintable, IComparable, ICloneable, IJson
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }

        public Student()
        {
            Id = Guid.NewGuid();
            Name = string.Empty;
            Surname = string.Empty;
        }
        public Student(string name, string surname)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
        }

        public void Print()
        {
            Console.WriteLine(@$"
StudentId: {Id}
Name: {Name}
Surname: {Surname}
BirthDate: {BirthDate}
");
        }

        public override string ToString()
        {
            return $"Student: {Id}";
        }

        public int CompareTo(object? obj)
        {
            if (obj is Student student)
            {
                Console.WriteLine("Compare: {0} and {1}", BirthDate, student.BirthDate);
                return BirthDate.CompareTo(student.BirthDate);
            }
            throw new NotImplementedException("Use only Student");
        }

        public object Clone()
        {
            Student temp = (Student)this.MemberwiseClone();
            return temp;
        }

        public string ToJson()
        {
            string result = "{\n  \"Id\" : ";
            result += $"\"{Id}\"\n  ";
            result += $"\"Name\" : \"{Name}\"\n  ";
            result += $"\"Surname\" : \"{Surname}\"\n  ";
            result += "\"BirthDate\" : \"";
            if (BirthDate.Day < 10)
            {
                result += "0";
            }

            result += $"{BirthDate.Day}-";

            if (BirthDate.Month < 10)
            {
                result += "0";
            }

            result += $"{BirthDate.Month}-{BirthDate.Year}\"\n";

            result += '}';

            

            return result ;
        }
    }
}
