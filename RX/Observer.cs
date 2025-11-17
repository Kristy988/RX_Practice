using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX
{
    public class Observer<T>
    {
        private Action<T> next { get; set; }
        private Action<string> error { get; set; }
        private Action complete { get; set; }
        public Observer(Action<T> next, Action<string> error, Action complete)
        {
            this.next = next;
            this.error = error;
            this.complete = complete;
        }

        // 更新最新訊息
        public void Next(T message)
        {
            next.Invoke(message);
        }

        public void Error(string errorMsg)
        {
            error.Invoke(errorMsg);
        }

        public void Complete()
        {
            complete.Invoke();
        }
    }
}
