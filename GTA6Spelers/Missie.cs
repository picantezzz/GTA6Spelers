using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA6Spelers
{
    internal class Missie
    {

        public int Beloning { get; set; }
        public string Missienaam { get; set; }

        public int Speeltijd { get; set; }


        public Missie(int beloning,string missienaam,int speeltijd)
        {

            Beloning = beloning;
            Missienaam = missienaam;
            Speeltijd = speeltijd;
        }

        public string langeofkortemissie()
        {

            


            if (Speeltijd>25)
            {
                return "Lang";
            }
            else
            {
                return "kort";
            }
        }

        public override string ToString()
        {
            return $"{Missienaam} ({Speeltijd} min)";
            
        }
    }
}
