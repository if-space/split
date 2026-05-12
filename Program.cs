using System;

namespace lessons
{
    class Programm
    {
        static void Main(string[] args)
        {
            string line = "adam sam kolin";
            string[] names = line.Split();

            foreach(string name in names)
            {
                Console.WriteLine(name);
            }
        }
    }
}