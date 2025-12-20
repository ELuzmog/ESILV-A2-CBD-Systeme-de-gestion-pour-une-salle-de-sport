using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminConnexion
    {
        public static void Connexion()
        {
            // OBJECTIF : Proposer un écran de connexion administrateur
            //
            // PRINCIPLE :
            // - On vérifie le couple (login, mot de passe) dans la table Administrateur
            // - Si l'authentification réussit, on récupère le champ "role" (principal/secondaire)
            // - Ensuite, on ouvre le MenuAdmin en lui transmettant le rôle pour gérer les droits

            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine(" CONNEXION ADMIN");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            // Saisie sécurisée : LireTexte impose une saisie non vide, afin d'éviter un login/mdp vides
            string login = ConsoleUtils.LireTexte("Login : ");
            string mdp = ConsoleUtils.LireTexte("Mot de passe : ");

            // Connexion technique à MySQL via la méthode centralisée
            // L'utilisateur MySQL (Uid/Pwd) est défini dans Database.cs
            MySqlConnection cnx = Database.GetConnection();

            try
            {
                // Point sensible : cnx.Open() peut échouer si :
                // - serveur MySQL arrêté
                // - identifiants MySQL incorrects
                // - base absente
                // - problème réseau/port
                cnx.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de connexion à la base.");
                Console.WriteLine(ex.Message);
                ConsoleUtils.Pause();
                return;
            }

            // Authentification via requête paramétrée :
            // - On évite la concaténation de chaînes (plus propre et plus sûr)
            // - On récupère uniquement "role" car c'est la donnée utile pour l'autorisation
            string sql = @"SELECT role FROM Administrateur WHERE login=@login AND mot_de_passe=@mdp";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@mdp", mdp);

            // ExecuteReader : on attend potentiellement une ligne résultat
            MySqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                // Une ligne trouvée => identifiants corrects
                // Le rôle sert ensuite à afficher/masquer certaines actions
                string role = r.GetString(0);

                cnx.Close();
                MenuAdmin.Afficher(role);
            }
            else
            {
                // Aucune ligne => identifiants invalides
                cnx.Close();
                Console.WriteLine("\nIdentifiants incorrects...");
                ConsoleUtils.Pause();
            }
        }
    }
}