using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 報社
{
    internal class MilkShop : ISubject
    {
        List<IObserver> lstObservers; // 使用List來存放觀察者名單

        public MilkShop()
        {
            lstObservers = new List<IObserver>();
        }

        // 加入觀察者
        public void RegisterObserver(IObserver pObserver)
        {
            lstObservers.Add(pObserver);
        }

        // 移除觀察者
        public void RemoveObserver(IObserver pObserver)
        {
            if (lstObservers.IndexOf(pObserver) >= 0)
                lstObservers.Remove(pObserver);
        }

        // 發送通知給在監聽名單中的觀察者
        public void notifyObservers(string pContent)
        {
            foreach (IObserver observer in lstObservers)
            {
                observer.Update(pContent);
            }
        }

        // 訂閱報紙
        public void SubscribeMilk(IObserver pCustomer)
        {
            RegisterObserver(pCustomer);
        }

        // 取消訂閱報紙
        public void UnsubscribeMilk(IObserver pCustomer)
        {
            RemoveObserver(pCustomer);
        }

        // 發送新消息
        public void SendMilk(string pContent)
        {
            Console.WriteLine("Milk Pending..");
            notifyObservers(pContent);
        }
    }
}
