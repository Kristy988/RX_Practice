using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace 自製EventHandler
{
    internal class Eventhandler<T>
    {
        List<IObserver<T>> actions = new List<IObserver<T>>();

        //新增一個Observer
        public void AddListener(Action<T> action)
        {
            actions.Add(new Observer<T>(action));
        }

        public void RemoveListener(Action<T> action)
        {
            actions.RemoveAll(x => ((Observer<T>)x).action == action);
        }


        public void Invoke(T t)
        {
            foreach (IObserver<T> action in actions)
            {
                action.Update(t);
            }
        }

    }
}
