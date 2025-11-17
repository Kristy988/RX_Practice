using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX
{
    public class Subscription<T>
    {
        Observer<T> observer;
        Subject<T> subject;
        public Subscription(Observer<T> observer, Subject<T> subject) // observer = newobserver
        {
            this.observer = observer;
            this.subject = subject;
        }

        public void Unsubscribe()
        {
            subject.Remove(observer);
            Console.WriteLine("Removed");
        }
    }
}
