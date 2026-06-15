using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1varCons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string inputFile = "numbers.txt";
            string FileRes = "res.txt";

            try
            {
                string txt = File.ReadAllText(inputFile);
                List<int> num = txt
                    .Split(new char[] { ' ', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();
                num.Reverse();
                File.WriteAllText(FileRes, string.Join(" ", num));

                Console.WriteLine("Числа записаны в обратном порядке в файл: " + FileRes);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}
