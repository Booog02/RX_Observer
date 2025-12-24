using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace RX練習
{
    internal class LocationObservable : IMyObservable
    {
        public List<IMyObserver> observers = new List<IMyObserver>();


        //public IDisposable Subscribe(IObserver<Location> observer)
        //{
        //    if (!observers.Contains(observer))
        //    {
        //        observers.Add(observer);
        //    }
        //    return null;
        //}

        //public void Next(Location location)
        //{
        //    for (int i = 0; i < observers.Count; i++)
        //    {
        //        observers[i].OnNext(location);
        //    }
        //}

        public void Notify(Location location)
        {
            for (int i = 0; i < observers.Count; i++)
            {
                observers[i].Next(location);
            }
        }

        public void Subscribe(IMyObserver observer)
        {

            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

    }
}
