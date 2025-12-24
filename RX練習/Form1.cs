using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Location = RX練習.Location;
namespace RX練習
{
    public partial class Form1 : Form
    {
        private LocationObservable observable = new LocationObservable();
        public Form1()
        {
            InitializeComponent();

            var boog = new LocationObserver("Boog");
            var leo = new LocationObserver("Leo");

            observable.Subscribe(boog);
            observable.Subscribe(leo);

        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            Location location = new Location(e.X, e.Y);
            observable.Notify(location);
            //Console.WriteLine(location.ToString());
        }
    }
}
