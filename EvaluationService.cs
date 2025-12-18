using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class EvaluationService
    {
        // Ici, chaque méthode correspond à un "rapport" simple :
        // on ouvre une connexion, on exécute une requête SQL, on affiche le résultat, puis on ferme la connexion

        // 1) COUNT
        public static void NbTotalMembres()
        {
            // But : afficher le nombre total de membres en base
            // Requête d'agrégation simple : COUNT(*)
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("NB TOTAL DE MEMBRES");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = "SELECT COUNT(*) FROM Membre;";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);

            // ExecuteScalar : adapté quand la requête renvoie une seule valeur
            object result = cmd.ExecuteScalar();
            Console.WriteLine("Nombre total de membres : " + result);

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 2) GROUP BY
        public static void StatutsMembres()
        {
            // But : séparer les membres par statut (valide / en_attente)
            // Requête : GROUP BY + COUNT
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("MEMBRES PAR STATUT");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            string sql = @"SELECT statut_inscription, COUNT(*) FROM Membre GROUP BY statut_inscription;";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);

            // ExecuteReader car la requête renvoie plusieurs lignes (1 ligne par statut)
            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                // Colonne 0 : statut, colonne 1 : nombre
                Console.WriteLine($"{r.GetString(0)} : {r.GetInt32(1)}");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 3) JOIN + COUNT : participation par cours
        public static void ParticipationParCours()
        {
            // But : connaître le nombre de réservations par cours
            // LEFT JOIN pour afficher aussi les cours avec 0 réservation
            // GROUP BY pour regrouper par cours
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
                Console.WriteLine($"{r.GetInt32(0)} - {r.GetString(1)} : {r.GetInt64(2)} réservation(s)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 4) Coachs les plus suivis (JOIN + COUNT)
        public static void CoachsLesPlusSuivis()
        {
            // But : savoir quels coachs sont les plus suivis via les réservations
            //
            // Logique :
            // - Un coach anime des cours (Coach -> Cours)
            // - Les membres réservent des cours (Cours -> Reservation)
            // Donc on relie Coach -> Cours -> Reservation, puis on compte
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
                Console.WriteLine($"{r.GetInt32(0)} - {r.GetString(1)} {r.GetString(2)} : {r.GetInt64(3)} réservation(s)");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 5) LEFT JOIN : cours sans réservation
        public static void CoursSansReservation()
        {
            // But : lister les cours qui n'ont aucune réservation
            // Technique : LEFT JOIN + filtre sur les valeurs NULL côté réservation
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
                Console.WriteLine($"{r.GetInt32(0)} - {r.GetString(1)}");
            }

            // Si aucune ligne, on le dit clairement
            if (vide)
            {
                Console.WriteLine("Tous les cours ont au moins une réservation");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

        // 6) SOUS-REQUETE : membres qui ont réservé au moins une fois
        public static void MembresAyantReserve()
        {
            // But : afficher les membres qui apparaissent dans Reservation
            // On utilise une sous-requête IN pour respecter la contrainte "sous-requête"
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
                Console.WriteLine($"{r.GetInt32(0)} - {r.GetString(1)} {r.GetString(2)}");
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
            // But : exemple de requête ensembliste (UNION) demandée
            // On regroupe tous les noms (membres + coachs) sans doublons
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
