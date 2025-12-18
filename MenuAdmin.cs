using System;

namespace A2_CBD_Projet
{
    class MenuAdmin
    {
        public static void Afficher(string role)
        {
            // Menu admin : même menu pour tous, mais certaines actions sont réservées à l'admin principal (contrôle sur "role")
            string choix = "";

            // Boucle tant que l'utilisateur ne tape pas "0"
            while (choix != "0")
            {
                Console.Clear();
                Console.WriteLine("=== ESPACE ADMIN ===");
                Console.WriteLine("1 - Valider inscriptions");
                Console.WriteLine("2 - Ajouter un cours");
                Console.WriteLine("0 - Déconnexion");
                Console.Write("Choix : ");
                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        // Action autorisée pour principal et secondaire
                        AdminService.ValiderInscriptions();
                        break;

                    case "2":
                        // Ajout de cours seulement pour admin principal
                        // Si secondaire, on ne fait rien (et on ne lui affiche pas d'erreur ici)
                        if (role == "principal")
                            AdminService.AjouterCours();
                        break;
                }
            }
        }
    }
}