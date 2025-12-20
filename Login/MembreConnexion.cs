using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class MembreConnexion
    {
        public static void Connexion()
        {
            // OBJECTIF : Permettre la connexion d'un membre à l'espace "Membre"
            //
            // REGLE METIER :
            // La connexion n'est autorisée que si le membre est "validé", c'est-à-dire si statut_inscription = 'valide'
            // Cela modélise la validation par un administrateur

            Console.Clear();
            Console.WriteLine("=== CONNEXION MEMBRE ===");

            // Ici, la saisie se fait avec Console.ReadLine()
            // Le contrôle de non-vide pourrait être fait via ConsoleUtils.LireTexte, mais la logique de base reste : lire l'email et le mot de passe
            Console.Write("Email : ");
            string email = Console.ReadLine();

            Console.Write("Mot de passe : ");
            string mdp = Console.ReadLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // Requête :
            // - filtre sur email + mot_de_passe
            // - + contrainte de validation via statut_inscription='valide'
            // On récupère id_membre car c'est la donnée clé pour réserver/annuler ensuite
            string sql = @"SELECT id_membre FROM Membre WHERE email=@email AND mot_de_passe=@mdp AND statut_inscription='valide'";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mdp", mdp);

            // ExecuteReader : lecture d'un résultat éventuel
            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                // Une ligne existe => connexion acceptée
                // On transmet id_membre au menu membre (identité du membre connecté)
                int idMembre = reader.GetInt32(0);
                cnx.Close();
                MenuMembre.Afficher(idMembre);
            }
            else
            {
                // Aucune ligne :
                // - identifiants incorrects
                // - ou membre non validé (statut en_attente)
                cnx.Close();
                Console.WriteLine("Connexion refusée.");
                Console.ReadKey();
            }
        }
    }
}
