using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal class NewspaperOffice
    {
        public static Eventhandler<string> NewspaperHandler = new Eventhandler<string>();

        public static void SubscribeNewspaper(Action<string> name)
        {
            NewspaperHandler.AddListener(name);
        }
        //使用者取消訂閱
        public static void UnSubscribeNewspaper(Action<string> name)
        {
            NewspaperHandler.RemoveListener(name);
        }

        //發送最新消息
        public static void SendNewspaper(string message)
        {
            NewspaperHandler.Invoke(message);
        }

    }
}
