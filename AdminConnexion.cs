using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminConnexion
    {
        public static void Connexion()
        {
            // Ecran de connexion pour les administrateurs (principal / secondaire)
            // Le rôle est récupéré en base, puis on ouvre le menu admin avec les bons droits
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine(" CONNEXION ADMIN");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            // On force un login + mdp non vides (sinon l'utilisateur "valide" sans rien taper)
            string login = ConsoleUtils.LireTexte("Login : ");
            string mdp = ConsoleUtils.LireTexte("Mot de passe : ");

            // Connexion à la base via la méthode centralisée Database.GetConnection()
            MySqlConnection cnx = Database.GetConnection();

            try
            {
                // On ouvre la connexion : c'est ici que ça peut échouer (mauvais mot de passe MySQL, serveur non lancé, etc.)
                cnx.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de connexion à la base.");
                Console.WriteLine(ex.Message);
                ConsoleUtils.Pause();
                return;
            }

            // Requête d'authentification admin :
            // - On cherche la ligne correspondante login/mdp
            // - On récupère le champ role (principal ou secondaire)
            // Important : paramètres SQL pour éviter concaténation (plus propre et évite injection)
            string sql = @"SELECT role
                           FROM Administrateur
                           WHERE login=@login
                           AND mot_de_passe=@mdp";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@mdp", mdp);

            // ExecuteReader car on veut lire une éventuelle ligne résultat
            MySqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                // Si on a une ligne, l'authentification est validée
                // On récupère le rôle, puis on ouvre le menu admin
                string role = r.GetString(0);
                cnx.Close();
                MenuAdmin.Afficher(role);
            }
            else
            {
                // Sinon : identifiants incorrects
                cnx.Close();
                Console.WriteLine();
                Console.WriteLine("Identifiants incorrects...");
                ConsoleUtils.Pause();
            }
        }
    }
}
