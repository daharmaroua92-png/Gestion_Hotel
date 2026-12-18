using MySql.Data.MySqlClient;



namespace gestion_hotel.classe
{
    public class Database
    {
        // Informations de connexion
        private string serveur = "localhost";
        private string baseDonnees = "gestion_clients";
        private string utilisateur = "root";
        private string motDePasse = "";
        private uint port = 3306;

        // Objet de connexion
        private MySqlConnection connexion;

        // Constructeur
        public Database()
        {
            string chaineConnexion =
                $"Server={serveur};" +
                $"Port={port};" +
                $"Database={baseDonnees};" +
                $"Uid={utilisateur};" +
                $"Pwd={motDePasse};" +
                "CharSet=utf8mb4;";

            connexion = new MySqlConnection(chaineConnexion);
        }

        // Retourner la connexion
        public MySqlConnection GetConnection()
        {
            return connexion;
        }

        // Ouvrir la connexion
        public void Ouvrir()
        {
            if (connexion.State != System.Data.ConnectionState.Open)
            {
                connexion.Open();
            }
        }

        // Fermer la connexion
        public void Fermer()
        {
            if (connexion.State != System.Data.ConnectionState.Closed)
            {
                connexion.Close();
            }
        }
    }
}