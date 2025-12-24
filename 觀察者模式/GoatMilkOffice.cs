using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace 觀察者模式
{
    internal class GoatMilkOffice
    {
        List<IObserver> lstObservers = new List<IObserver>();

        public void RegisterObserver(IObserver pObserver)
        {
            if (!lstObservers.Contains(pObserver))
            {
                lstObservers.Add(pObserver);
            }
        }

        public void RemoveObserver(IObserver pObserver)
        {
            if (lstObservers.Contains(pObserver))
            {
                lstObservers.Remove(pObserver);
            }
        }

        public void notifyObservers(string pContent)
        {
            foreach (IObserver observer in lstObservers)
            {
                observer.Update(pContent);
            }
        }

        public void SubscribeGoatMilk(IObserver pCustomer)
        {
            RegisterObserver(pCustomer);
        }

        public void UnsubscribeGoatMilk(IObserver pCustomer)
        {
            RemoveObserver(pCustomer);
        }

        public void SendGoatMilk(string pContent)
        {
            Console.WriteLine("叮咚~新鮮羊奶已到達家門囉!");
            notifyObservers(pContent);
        }
    }
}
