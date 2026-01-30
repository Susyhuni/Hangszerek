using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangszerek
{
    public class vonos:hangszer
    {
        private int hurSzam;

        public vonos(string nev, string anyag,int hurSzam):base(nev,anyag)
        {
            this.hurSzam = hurSzam;
        }
        public void hangolas()
        {
            Console.WriteLine($"{hurSzam} húrt kell bahangolni");
        }
    }
}
