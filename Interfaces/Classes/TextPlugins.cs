using Interfaces.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Classes
{
    class UpperText : IPlugin
    {
        public void Process(string text)
        {
            Console.WriteLine(text.ToUpper());
        }
    }

    class Censor : IPlugin
    {
        public void Process(string text)
        {
            string[] censors = { "PIZZA", "BANANA", "ORANGE" };
            char[] temp = new char[text.Length];
            
            for (int i = 0; i < text.Length; i++)
            {
                temp[i] = text.ToUpper()[i];
            }

            for (int i = 0; i < text.Length; i++) {
                int index = 0;
                bool word = false;
                for (int j = 0;  j < censors.Length; j++)
                {
                    if (temp[i] == censors[j].First())
                    {
                        word = true;
                        index = j;
                    }
                }
                if (word) {
                    bool censor_select = true;
                for (int j = 0;j < censors[index].Length; j++)
                    {
                        
                        if (i + j < temp.Length)
                        {
                            if (temp[i + j] != censors[index][j])
                            {
                                censor_select = false;
                            }
                        }
                        else
                        {
                            censor_select = false;
                        }
                        
                    }
                    if (censor_select)
                    {
                        for (int j = 0; j < censors[index].Length; j++)
                        {
                            temp[i+j] = '*';
                        }
                    }
                }

            }

            string temp_Str = string.Empty;

            for (int i = 0; i < text.Length; i++) { 
                if (temp[i] == '*')
                {
                    temp_Str += temp[i];
                }
                else
                {
                    temp_Str += text[i];
                }
            }

            Console.WriteLine(temp_Str);
        }
    }

    class InverseString : IPlugin
    {
        public void Process(string text)
        {
            string temp = string.Empty;

            for (int i = 1; i < text.Length + 1; i++) {
            temp += text[text.Length - i];
            }

            Console.WriteLine(temp);
        }

        
    }

    class RandomColors : IPlugin
    {
        public void Process(string text)
        {
            Random rnd = new Random();

            int temp = rnd.Next(1, 17);

            ConsoleColor color = ConsoleColor.Magenta;

            int count = 1;
            foreach (ConsoleColor col in Enum.GetValues(typeof(ConsoleColor)))
            {
                if (count == temp)
                {
                    color = col;
                    break;
                }
                count++;
            }

            Console.ForegroundColor = color;

            Console.WriteLine(text);

            Console.ResetColor();


        }
    }
}
