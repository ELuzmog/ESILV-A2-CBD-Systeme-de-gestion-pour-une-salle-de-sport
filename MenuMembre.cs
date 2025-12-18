using System;

namespace A2_CBD_Projet
{
    class MenuMembre
    {
        public static void Afficher(int idMembre)
        {
            // Menu membre :
            // idMembre est passé en paramètre car il identifie le membre connecté
            // Cet id sert ensuite pour réserver/annuler proprement en base
            string choix = "";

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

                switch (choix)
                {
                    case "1":
                        // Affiche les cours existants (SELECT)
                        ReservationService.AfficherCours();
                        break;

                    case "2":
                        // Réservation : nécessite l'id du membre connecté
                        ReservationService.Reserver(idMembre);
                        break;

                    case "3":
                        // Annulation : nécessite aussi l'id du membre, pour empêcher de supprimer la réservation de quelqu'un d'autre
                        ReservationService.Annuler(idMembre);
                        break;
                }
            }
        }
    }
}
