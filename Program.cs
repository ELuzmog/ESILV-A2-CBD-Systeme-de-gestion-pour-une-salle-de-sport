using System;

namespace A2_CBD_Projet
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variable qui stocke le choix du menu principal
            // On la garde en string pour accepter facilement "0", "1", "2", etc
            string choix;

            // Boucle principale : tant que l'utilisateur ne tape pas "0", on reste dans l'appli
            do
            {
                // On "nettoie" l'écran pour une interface plus lisible
                Console.Clear();

                // Affichage du titre (aéré avec des séparateurs)
                ConsoleUtils.Ligne();
                Console.WriteLine("SALLE DE SPORT");
                ConsoleUtils.Ligne();
                Console.WriteLine();

                // Menu principal : séparation claire des espaces
                Console.WriteLine("1 - Connexion membre");
                Console.WriteLine("2 - Inscription membre");
                Console.WriteLine("3 - Connexion administrateur");
                Console.WriteLine("4 - Evaluation / Statistiques");
                Console.WriteLine();
                Console.WriteLine("0 - Quitter");
                Console.WriteLine();

                // Lecture sécurisée : évite un choix vide
                // Le contrôle "choix invalide" est géré dans le switch
                choix = ConsoleUtils.LireTexte("Votre choix : ");

                // Navigation : chaque cas renvoie vers une interface / fonctionnalité
                switch (choix)
                {
                    case "1":
                        // Connexion membre (autorisé seulement si compte validé)
                        MembreConnexion.Connexion();
                        break;

                    case "2":
                        // Inscription membre : création en statut "en_attente"
                        MembreInscription.Inscription();
                        break;

                    case "3":
                        // Connexion admin : on récupère le rôle en base (principal/secondaire)
                        AdminConnexion.Connexion();
                        break;

                    case "4":
                        // Menu statistiques : regroupe toutes les requêtes de reporting
                        MenuEvaluation.Afficher();
                        break;

                    case "0":
                        // Sortie "propre"
                        Console.WriteLine("Au revoir.");
                        break;

                    default:
                        // Cas où l'utilisateur tape autre chose que 0/1/2/3/4
                        Console.WriteLine("Choix invalide.");
                        ConsoleUtils.Pause();
                        break;
                }

            } while (choix != "0");
        }
    }
}