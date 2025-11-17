using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace RX
{
    public class Subject<T>
    {
        List<Observer<T>> Observers = new List<Observer<T>>();
        public Subscription<T> Subscribe(Action<T> NextAction, Action<string> ErrorAction, Action CompleteAction)
        {
            Observer<T> newObserver = new Observer<T>(NextAction, ErrorAction, CompleteAction);
            Observers.Add(newObserver);
            return new Subscription<T>(newObserver, this);
        }
        public void next(T message)
        {
            foreach (Observer<T> observer in Observers)
            {
                try
                {
                    observer.Next(message);
                }
                catch (Exception e)
                {
                    observer.Error(e.ToString());
                }
            }
        }

        public void Remove(Observer<T> observer)
        {
            Observers.Remove(observer);
        }
    }
}
