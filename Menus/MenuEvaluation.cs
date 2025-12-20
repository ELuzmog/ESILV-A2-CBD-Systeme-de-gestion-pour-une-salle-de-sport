using System;

namespace A2_CBD_Projet
{
    class MenuEvaluation
    {
        public static void Afficher()
        {
            // Menu "Évaluation / Statistiques" :
            // On propose des indicateurs demandés par le sujet :
            // - infos membres (COUNT, GROUP BY)
            // - participation aux cours (JOIN, LEFT JOIN)
            // - coachs les plus suivis
            // - sous-requête
            // - union (ensembliste)
            string choix;

            do
            {
                Console.Clear();
                ConsoleUtils.Ligne();
                Console.WriteLine("EVALUATION / STATISTIQUES");
                ConsoleUtils.Ligne();
                Console.WriteLine();
                Console.WriteLine("1 - Nb total de membres (COUNT)");
                Console.WriteLine("2 - Nb membres validés / en attente (GROUP BY)");
                Console.WriteLine("3 - Participation par cours (JOIN + COUNT)");
                Console.WriteLine("4 - Coachs les plus suivis (JOIN + COUNT + ORDER BY)");
                Console.WriteLine("5 - Cours sans réservation (LEFT JOIN)");
                Console.WriteLine("6 - Membres qui ont réservé (SOUS-REQUETE)");
                Console.WriteLine("7 - UNION : noms membres + coachs (ENSEMBLISTE)");
                Console.WriteLine();
                Console.WriteLine("0 - Retour");
                Console.WriteLine();

                // LireTexte : évite le "choix vide"
                choix = ConsoleUtils.LireTexte("Votre choix : ");

                // Chaque option appelle une requête SQL différente dans EvaluationService.
                switch (choix)
                {
                    case "1":
                        EvaluationService.NbTotalMembres();
                        break;
                    case "2":
                        EvaluationService.StatutsMembres();
                        break;
                    case "3":
                        EvaluationService.ParticipationParCours();
                        break;
                    case "4":
                        EvaluationService.CoachsLesPlusSuivis();
                        break;
                    case "5":
                        EvaluationService.CoursSansReservation();
                        break;
                    case "6":
                        EvaluationService.MembresAyantReserve();
                        break;
                    case "7":
                        EvaluationService.UnionNomsMembresEtCoachs();
                        break;
                    case "0":
                        break;
                    default:
                        Console.WriteLine("Choix invalide...");
                        ConsoleUtils.Pause();
                        break;
                }

            } while (choix != "0");
        }
    }
}
