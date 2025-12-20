using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class ReservationService
    {
        // ROLE DE LA CLASSE
        // Cette classe gère la réservation et l'annulation de cours
        // Elle met en œuvre une règle métier importante : un membre ne peut pas réserver un cours si la capacité maximale est atteinte

        public static void AfficherCours()
        {
            // Objectif : afficher un planning lisible des cours + la disponibilité
            //
            // Logique SQL :
            // - LEFT JOIN pour compter les réservations même si le cours n'a aucune réservation
            // - COUNT(R.id_reservation) pour obtenir le nombre de participants actuels
            // - GROUP BY pour regrouper par cours
            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT C.id_cours, C.nom, C.horaire, C.capacite_max, COUNT(R.id_reservation) FROM Cours C LEFT JOIN Reservation R ON C.id_cours = R.id_cours GROUP BY C.id_cours, C.nom, C.horaire, C.capacite_max";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            ConsoleUtils.AfficherTitre("PLANNING DES COURS");

            // Format d'affichage homogène (tableau console).
            string format = "| {0,-4} | {1,-22} | {2,-15} | {3,-12} |";
            ConsoleUtils.AfficherEnteteTableau(format, "ID", "NOM DU COURS", "HORAIRE", "DISPONIBILITE");

            while (r.Read())
            {
                int id = r.GetInt32(0);
                string nom = r.GetString(1);
                string horaire = r.GetString(2);

                int max = r.GetInt32(3); // capacité max
                long actu = r.GetInt64(4); // nb réservations actuel (participants)
                long places = max - actu; // places restantes

                string dispo;

                // Choix simple : affichage "X places" ou "COMPLET"
                if (places > 0)
                {
                    dispo = places + " places";
                }
                else
                {
                    dispo = "COMPLET";
                }

                Console.WriteLine(String.Format(format, id, nom, horaire, dispo));
            }

            ConsoleUtils.Ligne();
            cnx.Close();
            ConsoleUtils.Pause();
        }

        public static void Reserver(int idMembre)
        {
            // Objectif :
            // réserver un cours pour le membre connecté
            // idMembre est connu (connexion membre) et sert pour l'insertion
            Console.Clear();
            ConsoleUtils.AfficherTitre("RESERVATION");

            int idCours = ConsoleUtils.LireEntier("ID du cours à réserver : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // ETAPE 1 : VERIFICATION DE CAPACITE
            // Cette étape met en œuvre la contrainte fonctionnelle :
            // "il n'est pas possible de réserver si la capacité est atteinte"
            //
            // On récupère :
            // - capacite_max du cours
            // - COUNT des réservations actuelles
            // Puis on compare actu >= max
            string sqlCheck = @"SELECT C.capacite_max, COUNT(R.id_reservation) FROM Cours C LEFT JOIN Reservation R ON C.id_cours = R.id_cours WHERE C.id_cours = @idc GROUP BY C.id_cours";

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
                // Aucun résultat => le cours n'existe pas.
                r.Close();
                Console.WriteLine("Erreur : Ce cours n'existe pas.");
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 2 : INSERTION DE LA RESERVATION
            // Si la capacité est disponible, on insère la réservation
            // CURDATE() est utilisé pour stocker la date du jour côté SQL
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
                // Cas typique :
                // si plus tard une contrainte d'unicité est ajoutée (membre + cours), une double réservation déclencherait une erreur
                Console.WriteLine("Erreur lors de la réservation (Déjà réservé ?)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        public static void Annuler(int idMembre)
        {
            // Objectif : annuler une réservation du membre connecté
            // On commence par afficher les réservations existantes du membre, puis on supprime celle qui est sélectionnée
            Console.Clear();
            ConsoleUtils.AfficherTitre("ANNULATION");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            Console.WriteLine("Réservations actuelles :");

            // JOIN Reservation -> Cours :
            // permet d'afficher le nom du cours et l'horaire pour rendre la liste compréhensible
            string sqlList = @"SELECT R.id_reservation, C.nom, C.horaire FROM Reservation R JOIN Cours C ON R.id_cours = C.id_cours WHERE R.id_membre = @idm";

            MySqlCommand cmdList = new MySqlCommand(sqlList, cnx);
            cmdList.Parameters.AddWithValue("@idm", idMembre);

            MySqlDataReader r = cmdList.ExecuteReader();

            while (r.Read())
            {
                Console.WriteLine("ID Resa : " + r.GetInt32(0) + " - " + r.GetString(1) + " (" + r.GetString(2) + ")");
            }

            r.Close();
            Console.WriteLine();

            // Saisie sécurisée de l'id de réservation à annuler
            int idReservation = ConsoleUtils.LireEntier("ID de la réservation à annuler : ");

            // DELETE sécurisé :
            // On filtre sur id_reservation ET id_membre,
            // ce qui empêche la suppression d'une réservation appartenant à un autre membre
            string sqlDelete = "DELETE FROM Reservation WHERE id_reservation = @id AND id_membre = @idm";
            MySqlCommand cmdDelete = new MySqlCommand(sqlDelete, cnx);
            cmdDelete.Parameters.AddWithValue("@id", idReservation);
            cmdDelete.Parameters.AddWithValue("@idm", idMembre);

            // nb = nombre de lignes supprimées :
            // - nb = 0 => id inexistant ou réservation ne correspondant pas au membre
            // - nb = 1 => suppression effectuée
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
