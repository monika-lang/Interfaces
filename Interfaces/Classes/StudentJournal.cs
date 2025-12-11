using Interfaces.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Entities
{
    internal class StudentJournal : IEnumerable, IJson
    {
        Random r;
        public Student[] students { get; private set; }
        public StudentJournal()
        {
            r = new Random();
            students = new Student[] {
                new Student
                {
                    Name="John",
                    Surname="Miller",
                    BirthDate= new DateTime(1997,3, 12)
                },
                new Student
                {
                    Name="Billy",
                    Surname="Mayson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015), 
                        r.Next(1,13),
                        r.Next(1, 25))
                },
                new Student
                {
                    Name="Steve",
                    Surname="Carlson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015),
                        r.Next(1,13),
                        r.Next(1, 25))
                },
                new Student
                {
                    Name="Mike",
                    Surname="Tyson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015),
                        r.Next(1,13),
                        r.Next(1, 25))
                },
            };
        }
        public void Sort(IComparer? comparer=null)
        {
            if (comparer != null)
            {
                Array.Sort(students, comparer);
            }
            else Array.Sort(students);
        }
        public IEnumerator GetEnumerator()
        {
            return students.GetEnumerator();
        }

        public Student this[int index]
        {
            get { return students[index]; }
            set { students[index] = value; }
        }

        public string ToJson()
        {
            string result = string.Empty;

            for (int i = 0; i < students.Length; i++)
            {
                result += $"{students[i].ToJson()}";
                if (i + 1 != students.Length)
                {
                    result += ",";
                }

                result += "\n";
            }

            return result;
        }
    }
}
