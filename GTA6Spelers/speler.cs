using GTA6Spelers;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
List<Missie> missies = new List<Missie>();
int langofkort =
namespace GTA6Spelers
{
    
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

        public int AantalkorteMissies()
        {
            
            if ()
            {

            }

        }

        public int AantallangeMissies()
        {

           

        }
        public int AantalMissies()
        {
            int aantalvolbrachtemissies = 0;

            return aantalvolbrachtemissies++;
            

        }

        

        public override string ToString()
        {
            return Gamertag;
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

            missies.Add(missie);
            

        }




    }
}
