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
                // Remplacement de $ par concaténation +
                Console.WriteLine("=== ESPACE ADMIN (" + role.ToUpper() + ") ===");
                Console.WriteLine("1 - Valider inscriptions");
                Console.WriteLine("2 - Ajouter un cours");

                if (role == "principal")
                {
                    Console.WriteLine("3 - Ajouter un coach");
                }

                Console.WriteLine("0 - Déconnexion");
                Console.Write("Choix : ");
                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        AdminService.ValiderInscriptions();
                        break;

                    case "2":
                        if (role == "principal")
                            AdminService.AjouterCours();
                        else
                            Console.WriteLine("Droits insuffisants.");
                        break;

                    case "3":
                        if (role == "principal")
                            AdminService.AjouterCoach();
                        else
                            Console.WriteLine("Droits insuffisants.");
                        break;

                    case "0":
                        break;
                }
            }
        }
    }
}