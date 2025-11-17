using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Subject<int> subject = new Subject<int>();
            Subscription<int> subscription = subject.Subscribe(data =>
            {
                Console.WriteLine($"subject 第一次訂閱: {data}");
            },
            err =>
            {
                Console.WriteLine("error: " + err);
            },
            () =>
            {
                Console.WriteLine("Complete!");
            }); //add listener
            subject.next(1);
            subscription.Unsubscribe();
            //subject.Subscribe(data => Console.WriteLine($"subject 第二次訂閱: {data}")); //add listener

            subject.next(2); //invoke
        }
    }
}
