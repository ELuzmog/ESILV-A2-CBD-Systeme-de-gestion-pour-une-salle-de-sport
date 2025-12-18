using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class AdminService
    {
        public static void ValiderInscriptions()
        {
            // Objectif : valider les membres "en_attente" en les passant à "valide"
            // C'est la fonctionnalité "valider inscription"
            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // Requête UPDATE simple : on valide tous ceux qui sont en attente
            string sql = "UPDATE Membre SET statut_inscription='valide' WHERE statut_inscription='en_attente'";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            cmd.ExecuteNonQuery();

            cnx.Close();
            Console.WriteLine("Inscriptions validées.");
            Console.ReadKey();
        }

        public static void AjouterCours()
        {
            // Ajout d'un cours
            // Ici on demande les champs essentiels : nom, horaire, capacité
            // Le reste (description, coach) est simplifié
            Console.Write("Nom : ");
            string nom = Console.ReadLine();

            Console.Write("Horaire : ");
            string horaire = Console.ReadLine();

            Console.Write("Capacité : ");
            int cap = int.Parse(Console.ReadLine());

            MySqlConnection cnx = Database.GetConnection();
            cnx.Open();

            // Insertion dans Cours :
            // - id auto-incrémenté : NULL
            // - description mise à '' (vide) pour rester simple
            // - id_coach fixé à 1 (simplification)
            string sql = @"INSERT INTO Cours
                           VALUES (NULL, @nom, '', @horaire, @cap, 1)";
            MySqlCommand cmd = new MySqlCommand(sql, cnx);
            
            // Paramètres : évite les concaténations et rend la requête plus "propre"
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@horaire", horaire);
            cmd.Parameters.AddWithValue("@cap", cap);

            cmd.ExecuteNonQuery();
            cnx.Close();

            Console.WriteLine("Cours ajouté.");
            Console.ReadKey();
        }
    }
}
