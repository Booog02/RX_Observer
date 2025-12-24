using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX練習
{
    internal interface IMyObservable
    {
        void Subscribe(IMyObserver observer);
        void Notify(Location location);
    }
}
