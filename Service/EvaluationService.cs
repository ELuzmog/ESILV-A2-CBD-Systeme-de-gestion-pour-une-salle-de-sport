using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class EvaluationService
    {
        // ROLE DE LA CLASSE
        // Cette classe regroupe les "rapports" statistiques demandés
        //
        // Principe commun :
        // - ouverture d'une connexion
        // - exécution d'une requête SQL (agrégation, join, sous-requête, union...)
        // - affichage en console
        // - fermeture de la connexion
        //
        // Chaque méthode correspond à un type de requête requis dans les contraintes du projet

        // 1) COUNT
        public static void NbTotalMembres()
        {
            // Objectif : afficher le nombre total de membres
            // SQL : fonction d'agrégation COUNT(*)
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("NB TOTAL DE MEMBRES");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = "SELECT COUNT(*) FROM Membre;";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);

            // ExecuteScalar est adapté quand une seule valeur est renvoyée
            object result = cmd.ExecuteScalar();
            Console.WriteLine("Nombre total de membres : " + result);

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 2) GROUP BY
        public static void StatutsMembres()
        {
            // Objectif : compter les membres par statut (valide / en_attente)
            // SQL : GROUP BY + COUNT.
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("MEMBRES PAR STATUT");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT statut_inscription, COUNT(*) FROM Membre GROUP BY statut_inscription;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);

            // ExecuteReader car plusieurs lignes (une par statut) sont renvoyées
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Console.WriteLine(r.GetString(0) + " : " + r.GetInt32(1));
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 3) JOIN + COUNT
        public static void ParticipationParCours()
        {
            // Objectif : connaître le nombre de réservations par cours
            //
            // Choix du LEFT JOIN :
            // permet d'inclure les cours sans réservation (compteur à 0)
            // GROUP BY : regroupe les réservations par cours
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("PARTICIPATION PAR COURS");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT C.id_cours, C.nom, COUNT(R.id_reservation) AS nb_reservations FROM Cours C LEFT JOIN Reservation R ON C.id_cours = R.id_cours GROUP BY C.id_cours, C.nom ORDER BY nb_reservations DESC;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Console.WriteLine(r.GetInt32(0) + " - " + r.GetString(1) + " : " + r.GetInt64(2) + " réservation(s)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 4) JOIN + COUNT : coachs les plus suivis
        public static void CoachsLesPlusSuivis()
        {
            // Objectif : déterminer quels coachs sont les plus suivis
            //
            // Logique relationnelle :
            // Coach -> Cours (un coach anime plusieurs cours)
            // Cours -> Reservation (un cours peut avoir plusieurs réservations)
            // On compte ensuite les réservations associées aux cours d'un coach
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("COACHS LES PLUS SUIVIS");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT CO.id_coach, CO.nom, CO.prenom, COUNT(R.id_reservation) AS nb_reservations FROM Coach CO JOIN Cours C ON CO.id_coach = C.id_coach LEFT JOIN Reservation R ON C.id_cours = R.id_cours GROUP BY CO.id_coach, CO.nom, CO.prenom ORDER BY nb_reservations DESC;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Console.WriteLine(r.GetInt32(0) + " - " + r.GetString(1) + " " + r.GetString(2) + " : " + r.GetInt64(3) + " réservation(s)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 5) LEFT JOIN : cours sans réservation
        public static void CoursSansReservation()
        {
            // Objectif : lister les cours sans aucune réservation
            // Technique : LEFT JOIN + condition "R.id_reservation IS NULL"
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("COURS SANS RESERVATION");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT C.id_cours, C.nom FROM Cours C LEFT JOIN Reservation R ON C.id_cours = R.id_cours WHERE R.id_reservation IS NULL;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            bool vide = true;

            while (r.Read())
            {
                vide = false;
                Console.WriteLine(r.GetInt32(0) + " - " + r.GetString(1));
            }

            if (vide)
            {
                Console.WriteLine("Tous les cours ont au moins une réservation");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 6) SOUS-REQUETE
        public static void MembresAyantReserve()
        {
            // Objectif : afficher les membres ayant réservé au moins une fois
            // Sous-requête IN : respecte la contrainte "sous-requête" imposée
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("MEMBRES AYANT RESERVE");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT id_membre, nom, prenom FROM Membre WHERE id_membre IN (SELECT id_membre FROM Reservation);";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            bool vide = true;

            while (r.Read())
            {
                vide = false;
                Console.WriteLine(r.GetInt32(0) + " - " + r.GetString(1) + " " + r.GetString(2));
            }

            if (vide)
            {
                Console.WriteLine("Aucun membre n'a encore réservé");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 7) UNION : requête ensembliste
        public static void UnionNomsMembresEtCoachs()
        {
            // Objectif : exemple de requête ensembliste
            // UNION permet de fusionner deux résultats en supprimant les doublons
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("UNION : NOMS MEMBRES + COACHS");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT nom FROM Membre UNION SELECT nom FROM Coach;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Console.WriteLine(r.GetString(0));
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }
    }
}
