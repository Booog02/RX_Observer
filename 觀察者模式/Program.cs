using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 觀察者模式
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 產生一間報社
            NewspaperOffice office = new NewspaperOffice();
            GoatMilkOffice goatMilkOffice = new GoatMilkOffice();

            // Arvin 想要訂閱報紙
            Customer arvin = new Customer("Arvin");
            office.SubscribeNewspaper(arvin);

            // Jack 想要訂閱報紙+羊奶
            Customer jack = new Customer("Jack");
            office.SubscribeNewspaper(jack);
            goatMilkOffice.SubscribeGoatMilk(jack);

            Customer Boog = new Customer("Boog");
            goatMilkOffice.SubscribeGoatMilk(Boog);

            Customer Mike = new Customer("Mike");
            goatMilkOffice.SubscribeGoatMilk(Mike);

            // 報社發送了第一則新聞
            office.SendNewspaper("News One.......");
            goatMilkOffice.SendGoatMilk("News One.......");

            // Arvin 不想看報紙了，要退訂
            office.UnsubscribeNewspaper(arvin);
            goatMilkOffice.UnsubscribeGoatMilk(jack);
            goatMilkOffice.UnsubscribeGoatMilk(Mike);

            // 報社發送了第二則新聞
            office.SendNewspaper("News Two.......");
            goatMilkOffice.SendGoatMilk("News Two.......");
            Console.Read();
        }
    }
}
