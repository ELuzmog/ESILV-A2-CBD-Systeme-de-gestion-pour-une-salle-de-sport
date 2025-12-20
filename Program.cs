using System;

namespace A2_CBD_Projet
{
    class Program
    {
        static void Main(string[] args)
        {
            string choix;

            // Boucle principale de l'application
            do
            {
                Console.Clear();
                ConsoleUtils.AfficherTitre("SALLE DE SPORT");

                Console.WriteLine("1 - Connexion membre");
                Console.WriteLine("2 - Inscription membre");
                Console.WriteLine("3 - Voir le planning des cours");
                Console.WriteLine("4 - Evaluation / Statistiques");
                Console.WriteLine("5 - Connexion administrateur");

                Console.WriteLine();
                Console.WriteLine("0 - Quitter");
                Console.WriteLine();

                choix = ConsoleUtils.LireTexte("Votre choix : ");

                switch (choix)
                {
                    case "1":
                        MembreConnexion.Connexion();
                        break;
                    case "2":
                        MembreInscription.Inscription();
                        break;
                    case "3":
                        ReservationService.AfficherCours();
                        break;
                    case "4":
                        MenuEvaluation.Afficher();
                        break;
                    case "5":
                        AdminConnexion.Connexion();
                        break;
                    case "0":
                        Console.WriteLine("Au revoir.");
                        break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        ConsoleUtils.Pause();
                        break;
                }

            } while (choix != "0");
        }
    }
}