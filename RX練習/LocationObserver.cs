using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX練習
{
    internal class LocationObserver : IMyObserver
    {
        public string name;
        public LocationObserver(string name)
        {
            this.name = name;
        }

        public void Next(Location location)
        {
            try
            {
                Console.WriteLine($"{name}收到的座標:{location.ToString()}");

            }
            catch (Exception e)
            {
                OnError(e);
            }
        }

        public void OnCompleted()
        {
            Console.WriteLine($"{name} 接收結束。");
        }

        public void OnError(Exception error)
        {
            Console.WriteLine($"{name}發生錯誤:{error.Message}");
        }

    }
}
