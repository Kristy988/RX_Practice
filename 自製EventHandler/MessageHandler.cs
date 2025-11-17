using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal class MessageHandler
    {
        //for SayHi
        public static Eventhandler<string> SayHiHandler = new Eventhandler<string>();


        public static void AddReceivedMessage(Action<string> name)
        {
            SayHiHandler.AddListener(name);
        }

        public static void SendMessage(string message)
        {
            SayHiHandler.Invoke(message);
        }


    }
}
