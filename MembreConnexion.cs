using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class MembreConnexion
    {
        public static void Connexion()
        {
            // Connexion membre :
            // On autorise la connexion uniquement si statut_inscription = 'valide'
            // Ça représente la validation par l'administrateur
            Console.Clear();
            Console.WriteLine("=== CONNEXION MEMBRE ===");

            Console.Write("Email : ");
            string email = Console.ReadLine();

            Console.Write("Mot de passe : ");
            string mdp = Console.ReadLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // Requête :
            // - on cherche un membre avec email+mot_de_passe
            // - et on impose qu'il soit validé
            // On récupère uniquement id_membre car c'est ce qui sert ensuite pour réserver / annuler
            string sql = @"SELECT id_membre FROM Membre WHERE email=@email AND mot_de_passe=@mdp AND statut_inscription='valide'";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mdp", mdp);

            // ExecuteReader car SELECT
            MySqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                // Si une ligne existe : connexion OK
                // On récupère l'id du membre, puis on ouvre son menu
                int idMembre = reader.GetInt32(0);
                cnx.Close();
                MenuMembre.Afficher(idMembre);
            }
            else
            {
                // Sinon : soit mauvais identifiants, soit membre non validé
                cnx.Close();
                Console.WriteLine("Connexion refusée.");
                Console.ReadKey();
            }
        }
    }
}