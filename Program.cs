using System;
using MySql.Data.MySqlClient;

namespace A2_CBD_Projet
{
    class Program
    {
        static void Main(string[] args)
        {
            // Point d’entrée de l’application
            // Cette méthode gère le menu principal et oriente vers les différentes fonctionnalités du projet
            string choix;

            // Boucle principale : l’application reste active tant que l’utilisateur ne choisit pas l’option de sortie
            do
            {
                Console.Clear();

                // Affichage du titre principal de l’application
                ConsoleUtils.AfficherTitre("SALLE DE SPORT");

                // Menu principal : chaque option correspond à une interface spécifique
                Console.WriteLine("1 - Connexion membre");
                Console.WriteLine("2 - Inscription membre");
                Console.WriteLine("3 - Voir le planning des cours");
                Console.WriteLine("4 - Evaluation / Statistiques");
                Console.WriteLine("5 - Connexion administrateur");
                Console.WriteLine();
                Console.WriteLine("0 - Quitter");
                Console.WriteLine();

                // Lecture sécurisée du choix utilisateur
                choix = ConsoleUtils.LireTexte("Votre choix : ");

                try
                {
                    // Orientation vers la fonctionnalité choisie
                    switch (choix)
                    {
                        case "1":
                            // Accès à l’espace membre après authentification
                            MembreConnexion.Connexion();
                            break;

                        case "2":
                            // Inscription d’un nouveau membre
                            // (statut initial : en attente de validation)
                            MembreInscription.Inscription();
                            break;

                        case "3":
                            // Consultation simple de la liste des cours
                            ReservationService.AfficherCours();
                            break;

                        case "4":
                            // Accès à l’interface d’évaluation et de statistiques
                            MenuEvaluation.Afficher();
                            break;

                        case "5":
                            // Accès à l’espace administrateur
                            AdminConnexion.Connexion();
                            break;

                        case "0":
                            // Sortie propre de l’application
                            Console.WriteLine("Au revoir.");
                            break;

                        default:
                            // Gestion d’un choix incorrect
                            Console.WriteLine("Choix invalide.");
                            ConsoleUtils.Pause();
                            break;
                    }
                }
                catch (MySqlException ex)
                {
                    // Serveur arrêté, base absente ou identifiants refusés : on revient au menu au lieu de planter
                    Console.WriteLine("Erreur de base de données : " + ex.Message);
                    ConsoleUtils.Pause();
                }

            } while (choix != "0");
        }
    }
}
