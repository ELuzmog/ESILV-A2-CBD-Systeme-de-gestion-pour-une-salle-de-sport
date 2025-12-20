using System;

namespace A2_CBD_Projet
{
    class MenuAdmin
    {
        public static void Afficher(string role)
        {
            // OBJECTIF : Proposer un menu administrateur avec des droits différents selon le rôle (principal ou secondaire)
            //
            // MECANISME :
            // - Le rôle est transmis depuis AdminConnexion après authentification.
            // - Certaines options sont accessibles uniquement si role == "principal"
            string choix = "";

            // Boucle de menu : on reste dans l'espace admin tant que l'option "0" n'est pas choisie
            while (choix != "0")
            {
                Console.Clear();
                Console.WriteLine("=== ESPACE ADMIN (" + role.ToUpper() + ") ===");

                Console.WriteLine("1 - Gérer les demandes d'inscription");
                Console.WriteLine("2 - Ajouter un cours");

                // Option supplémentaire : suppression de cours
                Console.WriteLine("3 - Supprimer un cours");

                if (role == "principal")
                {
                    // Option coach réservée au rôle principal
                    Console.WriteLine("4 - Ajouter un coach");
                }

                Console.WriteLine("0 - Déconnexion");
                Console.Write("Choix : ");
                choix = Console.ReadLine();

                // Dispatch des actions : MenuAdmin ne fait pas de SQL directement, il délègue à AdminService
                switch (choix)
                {
                    case "1":
                        AdminService.GererDemandesInscription();
                        break;

                    case "2":
                        // Contrôle de droits au niveau "menu" pour éviter d'exposer une fonctionnalité non autorisée
                        if (role == "principal") AdminService.AjouterCours();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "3":
                        // Contrôle de droits identique pour la suppression
                        if (role == "principal") AdminService.SupprimerCours();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "4":
                        if (role == "principal") AdminService.AjouterCoach();
                        else Console.WriteLine("Droits insuffisants.");
                        break;

                    case "0":
                        // Sortie de la boucle => retour au programme principal
                        break;
                }
            }
        }
    }
}
