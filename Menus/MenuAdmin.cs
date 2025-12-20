using System;

namespace A2_CBD_Projet
{
    class MenuAdmin
    {
        public static void Afficher(string role)
        {
            string choix = "";

            while (choix != "0")
            {
                Console.Clear();
                Console.WriteLine("=== ESPACE ADMIN (" + role.ToUpper() + ") ===");

                Console.WriteLine("1 - Gérer les demandes d'inscription");
                Console.WriteLine("2 - Ajouter un cours");

                // NOUVELLE OPTION
                Console.WriteLine("3 - Supprimer un cours");

                if (role == "principal")
                {
                    // Décalage de l'option coach
                    Console.WriteLine("4 - Ajouter un coach");
                }

                Console.WriteLine("0 - Déconnexion");
                Console.Write("Choix : ");
                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AdminService.GererDemandesInscription();
                        break;

                    case "2":
                        if (role == "principal") AdminService.AjouterCours();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "3":
                        // On vérifie les droits pour la suppression aussi
                        if (role == "principal") AdminService.SupprimerCours();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "4":
                        if (role == "principal") AdminService.AjouterCoach();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "0": break;
                }
            }
        }
    }
}