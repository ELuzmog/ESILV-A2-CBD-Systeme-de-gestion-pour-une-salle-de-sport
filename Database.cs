using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class Database
    {
        public static MySqlConnection GetConnection()
        {
            // Objectif : centraliser la chaîne de connexion dans un seul endroit
            // Comme ça, si on change le serveur / user / mdp, on ne le change qu'ici
            // L'application C# s'appuie ensuite sur cette méthode partout...
            return new MySqlConnection(
                "Server=127.0.0.1;Database=SalleDeSport;Uid=admin_principal;Pwd=admin123;"
            );
        }
    }
}
