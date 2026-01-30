using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangszerek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            hangszer h =new hangszer("fuvola","fa");
            h.Info();
            vonos v = new vonos("hárfa", "fém", 8);
            v.Info();
            v.hangolas();

            gyüjtemény gy = new gyüjtemény();
            gy.Hozzad(h);
            

        }
    }
}
