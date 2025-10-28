using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        public class Calculator
        {
            public int Sum(int a, int b) => a + b;
            private void PrintResult(int result) => Console.WriteLine(result);


            public class User
            {
                public int Id { get; set; }
                public string Name { get; set; }
                public string Email { get; set; }
                public string Password { get; set; }
            }

        }
    }
}

