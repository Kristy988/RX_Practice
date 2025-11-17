using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    internal interface IObserver<T>
    {
        void Update(T pMessage);
    }
}
