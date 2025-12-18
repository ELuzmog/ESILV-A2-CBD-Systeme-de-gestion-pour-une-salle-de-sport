using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class ReservationService
    {
        public static void AfficherCours()
        {
            // Objectif : afficher tous les cours disponibles
            // On fait un SELECT simple sur la table Cours
            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = "SELECT id_cours, nom, horaire FROM Cours";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);

            // ExecuteReader : utilisé quand on récupère plusieurs lignes
            MySqlDataReader r = cmd.ExecuteReader();

            Console.WriteLine("Cours disponibles :");
            while (r.Read())
            {
                // r.GetInt32(0) -> id_cours
                // r.GetString(1) -> nom
                // r.GetString(2) -> horaire
                Console.WriteLine($"{r.GetInt32(0)} - {r.GetString(1)} ({r.GetString(2)})");
            }

            // On ferme la connexion après lecture
            cnx.Close();

            // Pause simple pour laisser le temps de lire
            Console.ReadKey();
        }

        public static void Reserver(int idMembre)
        {
            // Objectif : ajouter une réservation pour le membre connecté
            // idMembre est passé en paramètre depuis MenuMembre (membre déjà authentifié)
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("RESERVATION");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            // On demande l'id du cours à réserver et on sécurise l'entrée (entier)
            int idCours = ConsoleUtils.LireEntier("ID du cours à réserver : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // INSERT sur Reservation :
            // - id_reservation = NULL (auto-incrément)
            // - date_reservation = CURDATE() (date du jour côté SQL)
            // - id_membre et id_cours viennent de l'utilisateur
            string sql = @"INSERT INTO Reservation
                   VALUES (NULL, CURDATE(), @idm, @idc)";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@idm", idMembre);
            cmd.Parameters.AddWithValue("@idc", idCours);

            try
            {
                // ExecuteNonQuery car INSERT (pas de résultat à lire)
                cmd.ExecuteNonQuery();
                Console.WriteLine("Réservation effectuée !");
            }
            catch
            {
                // Si l'idCours n'existe pas, MySQL renverra une erreur de clé étrangère
                // Autre cas possible : si plus tard on ajoute une contrainte d'unicité, ça pourrait aussi déclencher une erreur "déjà réservé"
                Console.WriteLine("Erreur : cours inexistant ou déjà réservé...");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        public static void Annuler(int idMembre)
        {
            // Objectif : permettre au membre connecté d'annuler UNE de ses réservations.
            // On sécurise la saisie de l'identifiant de réservation pour éviter les erreurs de type.
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("ANNULATION DE RESERVATION");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            // Lecture sécurisée de l'identifiant de réservation
            // LireEntier empêche le programme de planter si l'utilisateur tape autre chose qu'un nombre.
            int idReservation = ConsoleUtils.LireEntier("ID de la réservation à annuler : ");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // Requête DELETE :
            // - id_reservation : identifie la réservation
            // - id_membre : garantit qu'un membre ne peut supprimer QUE ses propres réservations
            string sql = @"DELETE FROM Reservation
                   WHERE id_reservation = @id
                   AND id_membre = @idm";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@id", idReservation);
            cmd.Parameters.AddWithValue("@idm", idMembre);

            // ExecuteNonQuery renvoie le nombre de lignes affectées
            int nbLignes = cmd.ExecuteNonQuery();

            cnx.Close();

            // Si aucune ligne n'a été supprimée, soit l'id est incorrect, soit la réservation n'appartient pas au membre connecté
            if (nbLignes == 0)
            {
                Console.WriteLine("Aucune réservation trouvée avec cet identifiant...");
            }
            else
            {
                Console.WriteLine("Réservation annulée avec succès !");
            }

            ConsoleUtils.Pause();
        }

    }
}