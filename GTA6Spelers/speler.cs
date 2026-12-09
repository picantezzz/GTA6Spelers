using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA6Spelers
{
    List<Missie> missies = new List<Missie>();
    internal class speler
    {
        public string Achernaam { get; set; }
        public string Gamertag { get; set; }
        public int Id { get; set; }
        private string volledigenaam;
       
        public string Voornaam { get; set; }

        public string Volledigenaam
        {
            get { return volledigenaam; }
            
        }
        private List<Missie> Missies;

        public List<Missie> missies
        {
            get { return Missies; }
           
        }


        public speler()
        {


        }
        public speler(int id,string voornaam,string gamertag,string achernaam)
        {

            Voornaam = voornaam;
            Achernaam = achernaam;
            Id = id;
            Gamertag = gamertag;

        }

        public int AantalMissies()
        {

            foreach (var missie in missies)
            {

            }

        }

        public int AantalkorteMissies()
        {
            int aantalkortemissies;

                if ()
            {

            }
            
        }

        public int AantallangeMissies()
        {


        }

        public override string ToString()
        {
            return {Gamertag}
        }

        public int totalebeloningen()
        {


        }
        public void verwijdermissie(Missie missie)
        {
            missies.Remove(missie);

        }
        public void voegmissietoe(Missie missie)
        {
           Missie missie = 
            

        }




    }
}
