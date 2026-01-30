using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangszerek
{
    internal class gyüjtemény
    {
        private List<hangszer> Hangszerek;

        public gyüjtemény()
        {
            Hangszerek = new List<hangszer>();
        }
        public void Hozzad(hangszer h)
        {
            bool vanE = false;
            foreach (var i in Hangszerek)
            {
                if (h.Hasinlit(i))
                    vanE = true;

                if(vanE==false)
                {
                    Hangszerek.Add(h);
                }
            }
        }

    }
}
