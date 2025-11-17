using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal class SayHi
    {
        public void SayHello(string name)
        {
            //Random rnd = new Random(Guid.NewGuid().GetHashCode());
            //int rate = rnd.Next(1, 11);
            //if (rate < 4)
            //{
            MessageHandler.SendMessage("Hello!");
            //}
            //else
            //{
            //    //MessageHandler.Finding(name);
            //}
        }
    }
}
