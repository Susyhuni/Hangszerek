using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangszerek
{
    public class hangszer
    {
        protected string nev;
        private string anyag;

        public hangszer(string nev, string anyag)
        {
            this.nev = nev;
            this.anyag = anyag;
        }
        public void Info()
        {
            Console.WriteLine($"A hangszer neve: {nev}, anyaga: {anyag}");

        }
        public bool Hasinlit(hangszer h2)
        {
            if(this.nev ==h2.nev)
                return true;
            else return false;
        }
    }
}
