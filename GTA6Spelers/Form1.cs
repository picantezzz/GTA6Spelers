using MySql.Data.MySqlClient;
using Mysqlx.Prepare;
namespace GTA6Spelers
{
    public partial class Form1 : Form
    {
        MySqlConnection objcon = new MySqlConnection("server=localhost; user id= ; database=gta6");
        MySqlCommand objcmd = new MySqlCommand("select idSpeler,Gamertag,Voornaam,Achternaam from speler order by Gamertag");
        public Form1()
        {
            MySqlConnection objcon = new MySqlConnection("server=localhost; user id= ; database=gta6");
            MySqlCommand objcmd = new MySqlCommand("select idSpeler,Gamertag,Voornaam,Achternaam from speler order by Gamertag");
            
            InitializeComponent();
        }

        private void Laadspelers()
        {

            MySqlConnection objcon = new MySqlConnection("server=localhost; user id= ; database=gta6");
            MySqlCommand objcmd = new MySqlCommand("select idSpeler,Gamertag,Voornaam,Achternaam from speler order by Gamertag");

        }
        private void LaadMissies(speler Speler)
        {

            MySqlConnection objcon = new MySqlConnection("server=localhost; user id= ; database=gta6");
            MySqlCommand objcmd = new MySqlCommand("select Missienaam,Speeltijd,Beloning from missie where speler_idSpeler=... order by IdMissie ");
            MySqlDataReader reader;

        }

    }
}
