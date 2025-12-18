using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class MembreInscription
    {
        public static void Inscription()
        {
            // Objectif : permettre à un utilisateur de déposer une demande d'inscription
            // La demande est enregistrée avec statut 'en_attente'
            // Un admin devra ensuite valider pour que le membre puisse se connecter
            Console.Clear();
            ConsoleUtils.Ligne();
            Console.WriteLine("INSCRIPTION MEMBRE");
            ConsoleUtils.Ligne();
            Console.WriteLine();

            // On collecte les infos du formulaire
            // LireTexte() empêche les champs vides, ce qui évite des insertions incohérentes
            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string email = ConsoleUtils.LireTexte("Email : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");
            string adresse = ConsoleUtils.LireTexte("Adresse : ");
            string mdp = ConsoleUtils.LireTexte("Mot de passe : ");

            MySqlConnection cnx = Database.GetConnection();

            try
            {
                // Si MySQL est arrêté ou credentials incorrects, on évite que l'appli crash
                cnx.Open();
            }
            catch
            {
                Console.WriteLine("Impossible de se connecter à la base.");
                ConsoleUtils.Pause();
                return;
            }

            // Insertion du membre :
            // - date_inscription = CURDATE() (date du jour côté SQL)
            // - statut_inscription = 'en_attente' (validation admin obligatoire)
            string sql = @"INSERT INTO Membre (nom, prenom, email, telephone, adresse, date_inscription, statut_inscription, mot_de_passe) VALUES (@nom, @prenom, @email, @tel, @adresse, CURDATE(), 'en_attente', @mdp)";

            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@prenom", prenom);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@tel", tel);
            cmd.Parameters.AddWithValue("@adresse", adresse);
            cmd.Parameters.AddWithValue("@mdp", mdp);

            // ExecuteNonQuery : car INSERT ne renvoie pas un tableau de résultats
            cmd.ExecuteNonQuery();
            cnx.Close();

            Console.WriteLine();
            Console.WriteLine("Inscription enregistrée");
            Console.WriteLine("Un administrateur doit valider votre compte...");
            ConsoleUtils.Pause();
        }
    }
}
