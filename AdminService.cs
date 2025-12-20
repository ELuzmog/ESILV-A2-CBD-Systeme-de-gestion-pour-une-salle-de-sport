using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminService
    {
        public static void ValiderInscriptions()
        {
            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();
            string sql = "UPDATE Membre SET statut_inscription='valide' WHERE statut_inscription='en_attente'";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            int nb = cmd.ExecuteNonQuery();
            cnx.Close();

            // Concaténation classique
            Console.WriteLine(nb + " inscription(s) validée(s).");
            ConsoleUtils.Pause();
        }

        public static void AjouterCoach()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("AJOUTER UN COACH");

            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string spe = ConsoleUtils.LireTexte("Spécialité : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = "INSERT INTO Coach (nom, prenom, specialite, telephone) VALUES (@n, @p, @s, @t)";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@n", nom);
            cmd.Parameters.AddWithValue("@p", prenom);
            cmd.Parameters.AddWithValue("@s", spe);
            cmd.Parameters.AddWithValue("@t", tel);

            cmd.ExecuteNonQuery();
            cnx.Close();

            Console.WriteLine("Nouveau coach ajouté avec succès.");
            ConsoleUtils.Pause();
        }

        public static void AjouterCours()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("AJOUTER UN COURS");

            string nom = ConsoleUtils.LireTexte("Nom du cours : ");
            string desc = ConsoleUtils.LireTexte("Description : ");
            string horaire = ConsoleUtils.LireTexte("Horaire : ");
            int cap = ConsoleUtils.LireEntier("Capacité max : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            Console.WriteLine();
            Console.WriteLine("--- Choix du Coach ---");
            string sqlCoachs = "SELECT id_coach, nom, prenom, specialite FROM Coach";
            MySqlCommand cmdList = new MySqlCommand(sqlCoachs, cnx);
            MySqlDataReader r = cmdList.ExecuteReader();
            while (r.Read())
            {
                // Concaténation classique
                Console.WriteLine(r.GetInt32(0) + " : " + r.GetString(1) + " " + r.GetString(2) + " (" + r.GetString(3) + ")");
            }
            r.Close();
            Console.WriteLine();

            int idCoach = ConsoleUtils.LireEntier("ID du Coach responsable : ");

            string sql = @"INSERT INTO Cours (nom, description, horaire, capacite_max, id_coach)
                           VALUES (@nom, @desc, @horaire, @cap, @idc)";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@horaire", horaire);
            cmd.Parameters.AddWithValue("@cap", cap);
            cmd.Parameters.AddWithValue("@idc", idCoach);

            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Cours ajouté avec succès.");
            }
            catch
            {
                Console.WriteLine("Erreur : L'ID Coach n'existe probablement pas.");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }
    }
}