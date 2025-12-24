using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subject練習
{
    internal interface IMySubject<T>
    {
        void Next(T value);
    }
}
