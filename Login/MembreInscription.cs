using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class MembreInscription
    {
        // OBJECTIF : Gérer l'inscription d'un membre
        //
        // DECISION D'ARCHITECTURE (simple et lisible) :
        // - Méthode Inscription() : partie "interface" (collecte des données)
        // - Méthode SauvegarderMembre() : partie "accès aux données" (INSERT en base)
        //
        // Cela permet de séparer l'affichage/saisie de la logique SQL, même si tout reste volontairement simple pour un projet console

        public static void Inscription()
        {
            Console.Clear();
            ConsoleUtils.AfficherTitre("INSCRIPTION MEMBRE");

            // Saisie sécurisée : chaque champ est imposé non vide
            string nom = ConsoleUtils.LireTexte("Nom : ");
            string prenom = ConsoleUtils.LireTexte("Prénom : ");
            string email = ConsoleUtils.LireTexte("Email : ");
            string tel = ConsoleUtils.LireTexte("Téléphone : ");
            string adresse = ConsoleUtils.LireTexte("Adresse : ");
            string mdp = ConsoleUtils.LireTexte("Mot de passe : ");

            // Création d'un objet Membre :
            // Ici, l'objet sert de conteneur de données (nom, prénom, etc.)
            // Cela évite de passer 6 paramètres séparés à la méthode de sauvegarde
            Membre nouveauMembre = new Membre(nom, prenom, email, tel, adresse, mdp);

            // Sauvegarde en base via une méthode dédiée
            SauvegarderMembre(nouveauMembre);
        }

        private static void SauvegarderMembre(Membre m)
        {
            // OBJECTIF : Enregistrer le membre en base de données
            //
            // REGLE METIER :
            // Un membre inscrit via le formulaire est "en_attente" par défaut, puis il sera validé par un administrateur

            MySqlConnection cnx = Database.GetConnection();

            try
            {
                cnx.Open();

                string sql = @"INSERT INTO Membre (nom, prenom, email, telephone, adresse, date_inscription, statut_inscription, mot_de_passe) VALUES (@nom, @prenom, @email, @tel, @adresse, CURDATE(), 'en_attente', @mdp)";

                // Requête paramétrée :
                // - meilleure lisibilité
                // - évite la concaténation et les erreurs liées aux quotes
                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@nom", m.Nom);
                cmd.Parameters.AddWithValue("@prenom", m.Prenom);
                cmd.Parameters.AddWithValue("@email", m.Email);
                cmd.Parameters.AddWithValue("@tel", m.Telephone);
                cmd.Parameters.AddWithValue("@adresse", m.Adresse);
                cmd.Parameters.AddWithValue("@mdp", m.MotDePasse);

                cmd.ExecuteNonQuery();

                Console.WriteLine();
                Console.WriteLine("Inscription réussie pour " + m.Nom + " " + m.Prenom);
                Console.WriteLine("Statut : En attente de validation administrateur.");
            }
            catch (Exception ex)
            {
                // Cas typiques :
                // - email déjà utilisé si contrainte UNIQUE
                // - problème de connexion / table absente
                Console.WriteLine("Erreur lors de l'inscription : " + ex.Message);
            }
            finally
            {
                // enfin : garantit la fermeture même si une exception survient
                cnx.Close();
                ConsoleUtils.Pause();
            }
        }
    }
}
