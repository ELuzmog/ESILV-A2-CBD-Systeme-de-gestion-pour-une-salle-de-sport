using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class ReservationService
    {
        public static void AfficherCours()
        {
            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT C.id_cours, C.nom, C.horaire, C.capacite_max, COUNT(R.id_reservation) 
                           FROM Cours C 
                           LEFT JOIN Reservation R ON C.id_cours = R.id_cours 
                           GROUP BY C.id_cours, C.nom, C.horaire, C.capacite_max";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            ConsoleUtils.AfficherTitre("PLANNING DES COURS");

            // Format classique pour String.Format
            string format = "| {0,-4} | {1,-22} | {2,-15} | {3,-12} |";

            ConsoleUtils.AfficherEnteteTableau(format, "ID", "NOM DU COURS", "HORAIRE", "DISPONIBILITE");

            while (r.Read())
            {
                int id = r.GetInt32(0);
                string nom = r.GetString(1);
                string horaire = r.GetString(2);
                int max = r.GetInt32(3);
                long actu = r.GetInt64(4);
                long places = max - actu;

                string dispo = "";

                // Remplacement de l'opérateur ternaire (?) par un if/else classique
                if (places > 0)
                {
                    dispo = places + " places";
                }
                else
                {
                    dispo = "COMPLET";
                }

                // Affichage formaté sans $
                Console.WriteLine(String.Format(format, id, nom, horaire, dispo));
            }

            ConsoleUtils.Ligne();
            cnx.Close();
            ConsoleUtils.Pause();
        }

        public static void Reserver(int idMembre)
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("RESERVATION");

            int idCours = ConsoleUtils.LireEntier("ID du cours à réserver : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // 1. VERIFICATION CAPACITE
            string sqlCheck = @"SELECT C.capacite_max, COUNT(R.id_reservation) 
                                FROM Cours C 
                                LEFT JOIN Reservation R ON C.id_cours = R.id_cours 
                                WHERE C.id_cours = @idc
                                GROUP BY C.id_cours";

            MySqlCommand cmdCheck = new MySqlCommand(sqlCheck, cnx);
            cmdCheck.Parameters.AddWithValue("@idc", idCours);

            MySqlDataReader r = cmdCheck.ExecuteReader();

            if (r.Read())
            {
                int max = r.GetInt32(0);
                long actu = r.GetInt64(1);
                r.Close();

                if (actu >= max)
                {
                    Console.WriteLine("Erreur : Ce cours est complet !");
                    cnx.Close();
                    ConsoleUtils.Pause();
                    return;
                }
            }
            else
            {
                r.Close();
                Console.WriteLine("Erreur : Ce cours n'existe pas.");
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // 2. INSERTION
            string sqlInsert = "INSERT INTO Reservation VALUES (NULL, CURDATE(), @idm, @idc)";
            MySqlCommand cmdInsert = new MySqlCommand(sqlInsert, cnx);
            cmdInsert.Parameters.AddWithValue("@idm", idMembre);
            cmdInsert.Parameters.AddWithValue("@idc", idCours);

            try
            {
                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("Réservation effectuée avec succès !");
            }
            catch
            {
                Console.WriteLine("Erreur lors de la réservation (Déjà réservé ?)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        public static void Annuler(int idMembre)
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("ANNULATION");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            Console.WriteLine("Vos réservations actuelles :");
            string sqlList = @"SELECT R.id_reservation, C.nom, C.horaire 
                               FROM Reservation R 
                               JOIN Cours C ON R.id_cours = C.id_cours 
                               WHERE R.id_membre = @idm";

            MySqlCommand cmdList = new MySqlCommand(sqlList, cnx);
            cmdList.Parameters.AddWithValue("@idm", idMembre);
            MySqlDataReader r = cmdList.ExecuteReader();

            while (r.Read())
            {
                // Concaténation classique (+)
                Console.WriteLine("ID Resa : " + r.GetInt32(0) + " - " + r.GetString(1) + " (" + r.GetString(2) + ")");
            }
            r.Close();
            Console.WriteLine();

            int idReservation = ConsoleUtils.LireEntier("ID de la réservation à annuler : ");

            string sqlDelete = "DELETE FROM Reservation WHERE id_reservation = @id AND id_membre = @idm";
            MySqlCommand cmdDelete = new MySqlCommand(sqlDelete, cnx);
            cmdDelete.Parameters.AddWithValue("@id", idReservation);
            cmdDelete.Parameters.AddWithValue("@idm", idMembre);

            int nb = cmdDelete.ExecuteNonQuery();
            cnx.Close();

            if (nb == 0)
            {
                Console.WriteLine("Aucune réservation trouvée.");
            }
            else
            {
                Console.WriteLine("Réservation annulée.");
            }

            ConsoleUtils.Pause();
        }
    }
}