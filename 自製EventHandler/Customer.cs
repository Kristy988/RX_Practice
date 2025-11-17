using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal class Customer
    {
        public String Name { get; set; }
        public Customer(string name)
        {
            Name = name;
        }

        public void ReceviedNewsPaper(string paper)
        {
            Console.WriteLine($"{Name} 收到了報紙上的最新消息: {paper}");
        }
    }
}
