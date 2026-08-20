using System;

namespace CodeGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 10; i++)
            {

                string code = Guid.NewGuid().ToString().Substring(0, 5);
                Console.WriteLine(code);

            }
        }
    }
}
