using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 報社
{
    internal interface IObserver
    {
        void Update(string pMessage);
    }
}
