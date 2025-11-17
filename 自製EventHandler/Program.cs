using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //MessageHandler.AddReceivedMessage(SayHiResponse);

            //SayHi sayHi = new SayHi();
            //sayHi.SayHello("Annette");


            Customer customer = new Customer("Kristy");
            Customer customer2 = new Customer("Arvin");

            NewspaperOffice.SubscribeNewspaper(customer.ReceviedNewsPaper);
            NewspaperOffice.SubscribeNewspaper(customer2.ReceviedNewsPaper);


            Console.WriteLine($"請輸入今天的頭版消息:");
            string news = Console.ReadLine();
            NewspaperOffice.SendNewspaper(news);

            NewspaperOffice.UnSubscribeNewspaper(customer2.ReceviedNewsPaper);
            Console.WriteLine($"請輸入第二則消息:");
            string news2 = Console.ReadLine();
            NewspaperOffice.SendNewspaper(news2);


            Console.ReadKey();
        }
        private static void SayHiResponse(string message)
        {
            ContactPerson person = new ContactPerson();
            person.ContactTheGuy(message);
        }

    }



}
