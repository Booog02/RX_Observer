using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subject練習
{
    public class MySubject<T> : IMySubject<T>
    {
        public List<Observer<T>> observers = new List<Observer<T>>();

        public Subscription<T> Subscribe(Action<T> OnNext, Action<string> OnError = null, Action OnComplete = null)
        {
            var observer = new Observer<T>
            {
                OnNext = OnNext,
                OnError = OnError,
                OnCompleted = OnComplete
            };

            observers.Add(observer);

            return new Subscription<T>(this, observer);

        }
        public void Remove(Observer<T> observer)
        {
            observers.Remove(observer);
        }

        public void Next(T value)
        {
            for (int i = 0; i < observers.Count; i++)
            {
                observers[i].OnNext(value);
            }
        }

    }
}
