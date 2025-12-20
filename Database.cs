using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class Database
    {
        public static MySqlConnection GetConnection()
        {
            // OBJECTIF : Centraliser la connexion à la base de données MySQL
            //
            // Intérêt :
            // - Toutes les informations de connexion sont regroupées au même endroit
            // - En cas de modification (utilisateur, mot de passe, nom de la base), un seul fichier est à modifier
            //
            // Cette méthode est statique car la classe Database ne représente aucun objet métier : elle fournit simplement un service technique
            //
            // Remarque : Les identifiants (Uid / Pwd) correspondent à un utilisateur MySQL et non aux administrateurs stockés dans la table Administrateur
            return new MySqlConnection(
                "Server=127.0.0.1;Database=SalleDeSport;Uid=admin_principal;Pwd=admin123;"
            );
        }
    }
}
