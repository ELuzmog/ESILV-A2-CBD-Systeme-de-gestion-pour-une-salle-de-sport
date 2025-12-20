using System;

namespace A2_CBD_Projet
{
    class MenuMembre
    {
        public static void Afficher(int idMembre)
        {
            // OBJECTIF : Proposer un menu pour le membre connecté
            //
            // idMembre est passé en paramètre car il identifie de manière unique le membre connecté
            // Cet identifiant est indispensable pour :
            // - réserver un cours (INSERT avec id_membre)
            // - annuler une réservation (DELETE filtré par id_membre)
            string choix = "";

            // Boucle du menu membre : on reste dans l'espace membre tant que l'option 0 n'est pas choisie
            while (choix != "0")
            {
                Console.Clear();
                Console.WriteLine("=== ESPACE MEMBRE ===");
                Console.WriteLine("1 - Voir les cours");
                Console.WriteLine("2 - Réserver un cours");
                Console.WriteLine("3 - Annuler une réservation");
                Console.WriteLine("0 - Déconnexion");
                Console.Write("Choix : ");
                choix = Console.ReadLine();

                // Délégation au service de réservation : MenuMembre se contente d'orchestrer l'affichage et les appels
                switch (choix)
                {
                    case "1":
                        ReservationService.AfficherCours();
                        break;

                    case "2":
                        ReservationService.Reserver(idMembre);
                        break;

                    case "3":
                        ReservationService.Annuler(idMembre);
                        break;
                }
            }
        }
    }
}