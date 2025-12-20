using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class MembreInscription
    {
        // Partie VUE : On demande les infos
        public static void Inscription()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("INSCRIPTION MEMBRE");

            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string email = ConsoleUtils.LireTexte("Email : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");
            string adresse = ConsoleUtils.LireTexte("Adresse : ");
            string mdp = ConsoleUtils.LireTexte("Mot de passe : ");

            // C'est ici que ça devient de la POO : on crée un objet
            Membre nouveauMembre = new Membre(nom, prenom, email, tel, adresse, mdp);

            // On envoie l'objet entier à la méthode de sauvegarde
            SauvegarderMembre(nouveauMembre);
        }

        // Partie MODELE : On enregistre l'objet en base
        private static void SauvegarderMembre(Membre m)
        {
            MySqlConnection cnx = Database.GetConnection();

            try
            {
                cnx.Open();
                // Utilisation des propriétés de l'objet m.Nom, m.Prenom, etc.
                string sql = @"INSERT INTO Membre 
                               (nom, prenom, email, telephone, adresse, date_inscription, statut_inscription, mot_de_passe) 
                               VALUES 
                               (@nom, @prenom, @email, @tel, @adresse, CURDATE(), 'en_attente', @mdp)";

                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@nom", m.Nom);
                cmd.Parameters.AddWithValue("@prenom", m.Prenom);
                cmd.Parameters.AddWithValue("@email", m.Email);
                cmd.Parameters.AddWithValue("@tel", m.Telephone);
                cmd.Parameters.AddWithValue("@adresse", m.Adresse);
                cmd.Parameters.AddWithValue("@mdp", m.MotDePasse);

                cmd.ExecuteNonQuery();

                Console.WriteLine();
                // Concaténation classique sans $
                Console.WriteLine("Inscription réussie pour " + m.Nom + " " + m.Prenom);
                Console.WriteLine("Statut : En attente de validation administrateur.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de l'inscription : " + ex.Message);
            }
            finally
            {
                cnx.Close();
                ConsoleUtils.Pause();
            }
        }
    }
}