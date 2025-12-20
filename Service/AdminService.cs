using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminService
    {
        public static void GererDemandesInscription()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("GESTION DES DEMANDES D'INSCRIPTION");

            List<Membre> demandes = new List<Membre>();
            MySqlConnection cnx = Database.GetConnection();

            // ETAPE 1 : Récupérer tous les gens en attente
            try
            {
                cnx.Open();
                string sql = "SELECT * FROM Membre WHERE statut_inscription='en_attente'";
                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                MySqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    // On crée un objet Membre pour chaque ligne trouvée
                    // Attention à bien récupérer l'ID (r.GetInt32(0)) car on en aura besoin pour valider
                    Membre m = new Membre(
                        r.GetString(1), // Nom
                        r.GetString(2), // Prenom
                        r.GetString(3), // Email
                        r.GetString(4), // Tel
                        r.GetString(5), // Adresse
                        r.GetString(8)  // Mdp (index dépend de ta table, vérifie l'ordre)
                    );
                    m.Id = r.GetInt32(0); // On stocke l'ID
                                          // On récupère aussi la date inscription pour l'affichage (index 6 souvent)
                                          // Mais pour simplifier, on a l'objet de base.

                    demandes.Add(m);
                }
                r.Close();
                cnx.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de lecture : " + ex.Message);
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // Si aucune demande
            if (demandes.Count == 0)
            {
                Console.WriteLine("Aucune demande en attente pour le moment.");
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 2 : Traiter chaque demande une par une
            int traite = 0;
            foreach (Membre m in demandes)
            {
                Console.Clear();
                ConsoleUtils.AfficherTitre("EXAMEN DU DOSSIER");

                // Affichage style "Fiche membre"
                Console.WriteLine("ID BDD      : " + m.Id);
                Console.WriteLine("Nom         : " + m.Nom.ToUpper());
                Console.WriteLine("Prénom      : " + m.Prenom);
                ConsoleUtils.Ligne();
                Console.WriteLine("Email       : " + m.Email);
                Console.WriteLine("Téléphone   : " + m.Telephone);
                Console.WriteLine("Adresse     : " + m.Adresse);
                ConsoleUtils.Ligne();
                Console.WriteLine();

                Console.WriteLine("Voulez-vous valider cette inscription ?");
                Console.WriteLine("[y] = Oui (Accepter)");
                Console.WriteLine("[n] = Non (Refuser et supprimer la demande)");
                Console.WriteLine("[ENTER] = Passer au suivant sans décider");

                Console.Write("Votre choix : ");
                string choix = Console.ReadLine().ToLower();

                if (choix == "y")
                {
                    // On valide
                    ExecuterRequete("UPDATE Membre SET statut_inscription='valide' WHERE id_membre=" + m.Id);
                    Console.WriteLine("-> Inscription VALIDÉE.");
                    traite++;
                }
                else if (choix == "n")
                {
                    // On refuse (Suppression)
                    ExecuterRequete("DELETE FROM Membre WHERE id_membre=" + m.Id);
                    Console.WriteLine("-> Inscription REFUSÉE (Dossier supprimé).");
                    traite++;
                }
                else
                {
                    Console.WriteLine("-> Dossier passé.");
                }

                Console.WriteLine("Appuyez pour passer au dossier suivant...");
                Console.ReadKey();
            }

            Console.Clear();
            Console.WriteLine("Fin de la liste.");
            Console.WriteLine(traite + " dossier(s) traité(s).");
            ConsoleUtils.Pause();
        }

        // Petite méthode utilitaire pour éviter de répéter le code de connexion
        private static void ExecuterRequete(string sql)
        {
            using (MySqlConnection cnx = Database.GetConnection())
            {
                cnx.Open();
                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                cmd.ExecuteNonQuery();
            }
        }

        public static void AjouterCoach()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("AJOUTER UN COACH");

            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string spe = ConsoleUtils.LireTexte("Spécialité : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");

            // POO : Création de l'objet
            Coach nouveauCoach = new Coach(nom, prenom, spe, tel);

            // Appel de la méthode métier
            SauvegarderCoach(nouveauCoach);
        }

        private static void SauvegarderCoach(Coach c)
        {
            MySqlConnection cnx = Database.GetConnection();
            try
            {
                cnx.Open();
                string sql = "INSERT INTO Coach (nom, prenom, specialite, telephone) VALUES (@n, @p, @s, @t)";
                MySqlCommand cmd = new MySqlCommand(sql, cnx);

                // On utilise les propriétés de l'objet 'c'
                cmd.Parameters.AddWithValue("@n", c.Nom);
                cmd.Parameters.AddWithValue("@p", c.Prenom);
                cmd.Parameters.AddWithValue("@s", c.Specialite);
                cmd.Parameters.AddWithValue("@t", c.Telephone);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Le coach " + c.Nom + " a été ajouté.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
            finally
            {
                cnx.Close();
                ConsoleUtils.Pause();
            }
        }

        public static void AjouterCours()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("AJOUTER UN COURS");

            string nom = ConsoleUtils.LireTexte("Nom du cours : ");
            string desc = ConsoleUtils.LireTexte("Description : ");

            // --- DEBUT NOUVELLE LOGIQUE HORAIRE ---
            Console.WriteLine();
            Console.WriteLine("--- Sélection du Jour ---");
            Console.WriteLine("1. Lundi");
            Console.WriteLine("2. Mardi");
            Console.WriteLine("3. Mercredi");
            Console.WriteLine("4. Jeudi");
            Console.WriteLine("5. Vendredi");
            Console.WriteLine("6. Samedi");
            Console.WriteLine("7. Dimanche");

            int choixJour = 0;
            // Boucle tant que le choix n'est pas entre 1 et 7
            while (choixJour < 1 || choixJour > 7)
            {
                choixJour = ConsoleUtils.LireEntier("Votre choix (1-7) : ");
            }

            // On convertit le chiffre en texte (Tableau simple)
            string[] jours = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
            // On fait -1 car les tableaux commencent à 0
            string jourSelect = jours[choixJour - 1];

            Console.WriteLine();
            Console.WriteLine("--- Sélection de l'Heure ---");

            int heure = -1;
            while (heure < 0 || heure > 23)
            {
                heure = ConsoleUtils.LireEntier("Heure (0-23) : ");
            }

            int minute = -1;
            while (minute < 0 || minute > 59)
            {
                minute = ConsoleUtils.LireEntier("Minutes (0-59) : ");
            }

            // Construction de la chaîne finale (ex: "Mardi 14h30")
            // Astuce : minute.ToString("00") permet d'avoir "05" au lieu de "5"
            string horaire = jourSelect + " " + heure + "h" + minute.ToString("00");

            Console.WriteLine("Horaire validé : " + horaire);
            Console.WriteLine();
            // --- FIN NOUVELLE LOGIQUE HORAIRE ---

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
            cmd.Parameters.AddWithValue("@horaire", horaire); // On utilise notre horaire généré
            cmd.Parameters.AddWithValue("@cap", cap);
            cmd.Parameters.AddWithValue("@idc", idCoach);

            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Cours ajouté avec succès !");
            }
            catch
            {
                Console.WriteLine("Erreur : L'ID Coach n'existe probablement pas.");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }


        public static void SupprimerCours()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("SUPPRIMER UN COURS");

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // ETAPE 1 : AFFICHER LES COURS AVEC LE NOM DU COACH
            Console.WriteLine("Voici la liste des cours actuels :");
            Console.WriteLine("------------------------------------------------");

            // Requête avec jointure pour avoir le nom du coach (plus lisible)
            string sqlAffiche = "SELECT C.id_cours, C.nom, C.horaire, Co.nom " +
                                "FROM Cours C " +
                                "JOIN Coach Co ON C.id_coach = Co.id_coach " +
                                "ORDER BY C.id_cours";

            MySqlCommand cmdAffiche = new MySqlCommand(sqlAffiche, cnx);
            MySqlDataReader r = cmdAffiche.ExecuteReader();

            // Liste pour vérifier que l'ID existe
            List<int> idsExistants = new List<int>();

            while (r.Read())
            {
                int idCourant = r.GetInt32(0);
                idsExistants.Add(idCourant);

                // Affichage sans le signe $ (concaténation classique)
                Console.WriteLine("ID [" + idCourant + "] : " + r.GetString(1));
                Console.WriteLine("           Horaire : " + r.GetString(2) + " | Coach : " + r.GetString(3));
                Console.WriteLine("------------------------------------------------");
            }
            r.Close();

            if (idsExistants.Count == 0)
            {
                Console.WriteLine("Aucun cours à supprimer.");
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 2 : CHOISIR LE COURS
            Console.WriteLine();
            Console.WriteLine("Tapez '0' pour annuler.");
            int idChoisi = ConsoleUtils.LireEntier("Entrez l'ID du cours à supprimer : ");

            if (idChoisi == 0)
            {
                cnx.Close();
                return;
            }

            if (!idsExistants.Contains(idChoisi))
            {
                Console.WriteLine("Erreur : Cet ID n'existe pas.");
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 3 : CONFIRMATION ET SUPPRESSION
            Console.WriteLine();
            Console.WriteLine("/!\\ ATTENTION /!\\");
            Console.WriteLine("Supprimer ce cours annulera toutes les réservations liées.");
            Console.Write("Confirmer la suppression ? (O/N) : ");
            string confirm = Console.ReadLine();

            if (confirm == "O" || confirm == "o")
            {
                try
                {
                    // A. Supprimer d'abord les réservations (Clé étrangère)
                    string sqlDelRes = "DELETE FROM Reservation WHERE id_cours = @id";
                    MySqlCommand cmdDelRes = new MySqlCommand(sqlDelRes, cnx);
                    cmdDelRes.Parameters.AddWithValue("@id", idChoisi);
                    cmdDelRes.ExecuteNonQuery();

                    // B. Supprimer le cours
                    string sqlDelCours = "DELETE FROM Cours WHERE id_cours = @id";
                    MySqlCommand cmdDelCours = new MySqlCommand(sqlDelCours, cnx);
                    cmdDelCours.Parameters.AddWithValue("@id", idChoisi);
                    cmdDelCours.ExecuteNonQuery();

                    Console.WriteLine("Succès : Le cours et ses réservations ont été supprimés.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur lors de la suppression : " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("Opération annulée.");
            }

            cnx.Close();
            ConsoleUtils.Pause();
        }

    }
}