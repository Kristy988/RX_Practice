using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 自製EventHandler
{
    //不管是Customer或是Message，都需要用觀察者給接起來
    internal class Observer<T> : IObserver<T>
    {
        public Action<T> action { get; set; }

        public Observer(Action<T> action)
        {
            this.action = action;
        }

        // 更新最新訊息
        public void Update(T message)
        {
            action.Invoke(message);
        }
    }
}
