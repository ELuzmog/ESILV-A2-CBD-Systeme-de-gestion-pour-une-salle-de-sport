using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminService
    {
        // ROLE DE LA CLASSE
        // Cette classe centralise les actions "administrateur"
        // Elle regroupe des fonctionnalités de gestion :
        // - traiter les demandes d'inscription (valider / refuser)
        // - ajouter des coachs
        // - ajouter / supprimer des cours
        //
        // Les méthodes sont statiques car la classe ne représente pas un objet métier : elle fournit uniquement des opérations (services) sur la base

        public static void GererDemandesInscription()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("GESTION DES DEMANDES D'INSCRIPTION");

            // On utilise une liste de Membre pour stocker toutes les demandes en attente, ce qui permet ensuite de parcourir les dossiers "un par un" en console
            List<Membre> demandes = new List<Membre>();

            MySqlConnection cnx = Database.GetConnection();

            // ETAPE 1 : LECTURE DES DEMANDES EN ATTENTE
            // On récupère tous les membres dont statut_inscription = 'en_attente'
            // Le but est de permettre une validation manuelle par l'administrateur
            try
            {
                cnx.Open();

                string sql = "SELECT * FROM Membre WHERE statut_inscription='en_attente'";
                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                MySqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    // Pour chaque ligne, on reconstruit un objet Membre
                    // Cela facilite l'affichage et le traitement (valider/supprimer) ensuite

                    // Attention importante :
                    // l'ordre des colonnes dépend du CREATE TABLE
                    // Les index utilisés doivent correspondre à l'ordre réel
                    Membre m = new Membre(
                        r.GetString(1), // Nom
                        r.GetString(2), // Prenom
                        r.GetString(3), // Email
                        r.GetString(4), // Tel
                        r.GetString(5), // Adresse
                        r.GetString(8)  // Mot de passe (index à vérifier si la table change)
                    );

                    // L'identifiant est stocké à part car il est indispensable pour valider (UPDATE) ou refuser (DELETE) ce membre précisément
                    m.Id = r.GetInt32(0);

                    demandes.Add(m);
                }

                r.Close();
                cnx.Close();
            }
            catch (Exception ex)
            {
                // Si une erreur survient (connexion, table, etc.), on ferme la connexion et on arrête la fonctionnalité pour éviter un état incohérent
                Console.WriteLine("Erreur de lecture : " + ex.Message);
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // Si aucune demande en attente, on informe clairement
            if (demandes.Count == 0)
            {
                Console.WriteLine("Aucune demande en attente pour le moment.");
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 2 : TRAITEMENT DES DEMANDES
            // On parcourt la liste et on décide pour chaque dossier :
            // - valider => UPDATE (statut_inscription = 'valide')
            // - refuser => DELETE (suppression de la ligne)
            int traite = 0;

            foreach (Membre m in demandes)
            {
                Console.Clear();
                ConsoleUtils.AfficherTitre("EXAMEN DU DOSSIER");

                // Affichage type "fiche"
                Console.WriteLine("ID BDD      : " + m.Id);
                Console.WriteLine("Nom         : " + m.Nom.ToUpper());
                Console.WriteLine("Prénom      : " + m.Prenom);
                ConsoleUtils.Ligne();
                Console.WriteLine("Email       : " + m.Email);
                Console.WriteLine("Téléphone   : " + m.Telephone);
                Console.WriteLine("Adresse     : " + m.Adresse);
                ConsoleUtils.Ligne();
                Console.WriteLine();

                Console.WriteLine("Valider cette inscription ?");
                Console.WriteLine("[y] = Oui (Accepter)");
                Console.WriteLine("[n] = Non (Refuser et supprimer la demande)");
                Console.WriteLine("[ENTER] = Passer au suivant sans décider");

                Console.Write("Choix : ");
                string choix = Console.ReadLine().ToLower();

                if (choix == "y")
                {
                    // Validation : mise à jour du statut
                    // Ici la requête est construite par concaténation
                    // Pour aller plus loin, on pourrait utiliser une requête paramétrée mais la version actuelle reste simple pour le projet
                    ExecuterRequete("UPDATE Membre SET statut_inscription='valide' WHERE id_membre=" + m.Id);
                    Console.WriteLine("-> Inscription VALIDÉE.");
                    traite++;
                }
                else if (choix == "n")
                {
                    // Refus : suppression de la demande
                    ExecuterRequete("DELETE FROM Membre WHERE id_membre=" + m.Id);
                    Console.WriteLine("-> Inscription REFUSÉE (Dossier supprimé).");
                    traite++;
                }
                else
                {
                    // Passage : aucune action
                    Console.WriteLine("-> Dossier passé.");
                }

                Console.WriteLine("Appuyer pour passer au dossier suivant...");
                Console.ReadKey();
            }

            Console.Clear();
            Console.WriteLine("Fin de la liste.");
            Console.WriteLine(traite + " dossier(s) traité(s).");
            ConsoleUtils.Pause();
        }

        // UTILITAIRE SQL
        // Cette méthode évite de répéter :
        // - création de connexion
        // - Open()
        // - ExecuteNonQuery()
        // Elle exécute une requête non SELECT (UPDATE / DELETE / INSERT)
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

            // Saisie guidée et non vide (LireTexte).
            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string spe = ConsoleUtils.LireTexte("Spécialité : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");

            // Création de l'objet Coach (approche POO : structurer les données)
            Coach nouveauCoach = new Coach(nom, prenom, spe, tel);

            // Persistance en base via une méthode dédiée
            SauvegarderCoach(nouveauCoach);
        }

        private static void SauvegarderCoach(Coach c)
        {
            // Objectif : insérer le coach dans la table Coach
            // La requête est paramétrée pour éviter les soucis de quotes et améliorer la lisibilité
            MySqlConnection cnx = Database.GetConnection();

            try
            {
                cnx.Open();

                string sql = "INSERT INTO Coach (nom, prenom, specialite, telephone) VALUES (@n, @p, @s, @t)";
                MySqlCommand cmd = new MySqlCommand(sql, cnx);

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

            // Saisie des éléments textuels demandés par le sujet (nom + description)
            string nom = ConsoleUtils.LireTexte("Nom du cours : ");
            string desc = ConsoleUtils.LireTexte("Description : ");

            // CONSTRUCTION GUIDEE DE L'HORAIRE
            // Le choix du jour + heure + minute permet :
            // - d'éviter des saisies incohérentes
            // - de standardiser le format stocké en base (ex : "Mardi 14h30")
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
            while (choixJour < 1 || choixJour > 7)
            {
                choixJour = ConsoleUtils.LireEntier("Choix (1-7) : ");
            }

            string[] jours = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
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

            // Construction : minute.ToString("00") force 2 chiffres (05 au lieu de 5)
            string horaire = jourSelect + " " + heure + "h" + minute.ToString("00");

            Console.WriteLine("Horaire validé : " + horaire);
            Console.WriteLine();

            // Capacité maximale : la contrainte CHECK en base impose normalement une valeur > 0
            int cap = 0;
            while (cap <= 0)
            {
                cap = ConsoleUtils.LireEntier("Capacité max (au moins 1) : ");
            }

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // CHOIX DU COACH RESPONSABLE
            // On affiche la liste des coachs pour guider la saisie de l'ID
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

            // INSERT paramétré : on enregistre le cours avec le coach choisi
            string sql = @"INSERT INTO Cours (nom, description, horaire, capacite_max, id_coach) VALUES (@nom, @desc, @horaire, @cap, @idc)";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@horaire", horaire);
            cmd.Parameters.AddWithValue("@cap", cap);
            cmd.Parameters.AddWithValue("@idc", idCoach);

            try
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("Cours ajouté avec succès !");
            }
            catch
            {
                // Cause fréquente : idCoach inexistant => contrainte de clé étrangère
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

            // ETAPE 1 : AFFICHAGE DES COURS
            // On affiche les cours avec le nom du coach pour rendre la sélection plus lisible
            // La jointure (Cours JOIN Coach) permet d'afficher une information "métier" : le cours, son horaire, et le coach associé
            Console.WriteLine("Liste des cours actuels :");
            Console.WriteLine("------------------------------------------------");

            string sqlAffiche = "SELECT C.id_cours, C.nom, C.horaire, Co.nom " + "FROM Cours C " + "JOIN Coach Co ON C.id_coach = Co.id_coach " + "ORDER BY C.id_cours";

            MySqlCommand cmdAffiche = new MySqlCommand(sqlAffiche, cnx);
            MySqlDataReader r = cmdAffiche.ExecuteReader();

            // Liste d'IDs existants pour vérifier que l'ID saisi existe réellement
            List<int> idsExistants = new List<int>();

            while (r.Read())
            {
                int idCourant = r.GetInt32(0);
                idsExistants.Add(idCourant);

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

            // ETAPE 2 : SELECTION DU COURS
            Console.WriteLine();
            Console.WriteLine("Entrer '0' pour annuler.");
            int idChoisi = ConsoleUtils.LireEntier("ID du cours à supprimer : ");

            if (idChoisi == 0)
            {
                cnx.Close();
                return;
            }

            // Vérification : empêche de tenter une suppression sur un ID inexistant
            if (!idsExistants.Contains(idChoisi))
            {
                Console.WriteLine("Erreur : cet ID n'existe pas.");
                cnx.Close();
                ConsoleUtils.Pause();
                return;
            }

            // ETAPE 3 : CONFIRMATION + SUPPRESSION
            // Important : la table Reservation dépend de Cours via une clé étrangère
            // Pour éviter une erreur, on supprime d'abord les réservations liées au cours, puis on supprime le cours
            Console.WriteLine();
            Console.WriteLine("/!\\ ATTENTION /!\\");
            Console.WriteLine("Supprimer ce cours annulera toutes les réservations liées.");
            Console.Write("Confirmer la suppression ? (O/N) : ");
            string confirm = Console.ReadLine();

            if (confirm == "O" || confirm == "o")
            {
                try
                {
                    // A. Suppression des réservations liées
                    string sqlDelRes = "DELETE FROM Reservation WHERE id_cours = @id";
                    MySqlCommand cmdDelRes = new MySqlCommand(sqlDelRes, cnx);
                    cmdDelRes.Parameters.AddWithValue("@id", idChoisi);
                    cmdDelRes.ExecuteNonQuery();

                    // B. Suppression du cours
                    string sqlDelCours = "DELETE FROM Cours WHERE id_cours = @id";
                    MySqlCommand cmdDelCours = new MySqlCommand(sqlDelCours, cnx);
                    cmdDelCours.Parameters.AddWithValue("@id", idChoisi);
                    cmdDelCours.ExecuteNonQuery();

                    Console.WriteLine("Succès : cours et réservations supprimés.");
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
