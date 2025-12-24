using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subject練習
{
    internal class Program
    {
        static void Main(string[] args)
        {

            MySubject<string> source = new MySubject<string>();

            Console.WriteLine("---第1次訂閱---");
            Subscription<string> subscription = source.Subscribe(x => Console.WriteLine($"Subject 第1次訂閱:{x}"));

            source.Next("1");
            source.Next("2");

            subscription.UnSubscribe();
            Console.WriteLine("---第2次訂閱---");
            source.Subscribe(x => Console.WriteLine($"Subject 第2次訂閱:{x}"));

            source.Next("3");
            source.Next("4");
            Console.ReadKey();
        }
    }
}
