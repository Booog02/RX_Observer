using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subject練習
{
    public class Observer<T>
    {
        public Action<T> OnNext { get; set; }
        public Action<string> OnError { get; set; }
        public Action OnCompleted { get; set; }

        public void Next(T value)
        {
            this.OnNext(value);
        }
    }
}
