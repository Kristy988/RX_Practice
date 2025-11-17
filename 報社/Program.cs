using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 報社
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 產生一間報社
            NewspaperOffice office = new NewspaperOffice();
            MilkShop milk = new MilkShop();

            // Arvin 想要訂閱報紙
            Customer arvin = new Customer("Arvin");
            office.SubscribeNewspaper(arvin);

            milk.SubscribeMilk(arvin);

            // Jack 想要訂閱報紙
            Customer jack = new Customer("Jack");
            office.SubscribeNewspaper(jack);

            // 報社發送了第一則新聞
            office.SendNewspaper("News One.......");
            milk.SendMilk("First Milk Arrived!");

            // Arvin 不想看報紙了，要退訂
            office.UnsubscribeNewspaper(arvin);

            // 報社發送了第二則新聞
            office.SendNewspaper("News Two.......");
            milk.SendMilk("Sec Milk Arrived!");

            Console.Read();
        }
    }
}
