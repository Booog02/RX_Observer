using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX練習
{
    internal interface IMyObserver
    {
        void Next(Location location);
    }
}
