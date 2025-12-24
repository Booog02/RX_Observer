using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subject練習
{
    public class Subscription<T>
    {
        private MySubject<T> mySubject;
        private Observer<T> observer;

        public Subscription(MySubject<T> mySubject, Observer<T> observer)
        {
            this.mySubject = mySubject;
            this.observer = observer;
        }

        public void UnSubscribe()
        {
            mySubject.Remove(observer);
        }
    }
}
