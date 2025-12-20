using System;

namespace A2_CBD_Projet
{
    class ConsoleUtils
    {
        // ROLE DE LA CLASSE
        // Cette classe regroupe des méthodes utilitaires liées à la console :
        // - affichage formaté
        // - saisie sécurisée
        //
        // Elle permet d’éviter la duplication de code et d’améliorer la lisibilité globale de l’application
        //
        // Les méthodes sont statiques car aucun état n’est conservé

        public static void AfficherTitre(string titre)
        {
            // Nettoyage de l’écran afin de rendre l’interface plus lisible
            Console.Clear();

            // Création d’une bordure visuelle
            string bordure = new string('=', 60);

            // Calcul approximatif du centrage du titre
            int longueur = titre.Length;
            int espacesTotal = 60 - longueur;
            int espacesGauche = espacesTotal / 2;

            string marge = new string(' ', espacesGauche);

            Console.WriteLine(bordure);
            Console.WriteLine(marge + titre.ToUpper());
            Console.WriteLine(bordure);
            Console.WriteLine();
        }

        public static void Ligne()
        {
            // Ligne de séparation utilisée pour structurer l’affichage
            Console.WriteLine(new string('-', 60));
        }

        public static void AfficherEnteteTableau(string formatString, params object[] colonnes)
        {
            // Méthode générique permettant d’afficher un entête de tableau avec un format homogène dans toute l’application
            Ligne();
            Console.WriteLine(String.Format(formatString, colonnes));
            Ligne();
        }

        public static void Pause()
        {
            // Pause permettant à l’utilisateur de lire les résultats avant de revenir au menu précédent
            Console.WriteLine();
            Console.WriteLine(">>> Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        public static int LireEntier(string message)
        {
            // Cette méthode sécurise la saisie d’un entier
            // Elle évite les exceptions liées à une saisie invalide en utilisant int.TryParse
            int valeur;
            bool ok;

            do
            {
                Console.Write(message);
                ok = int.TryParse(Console.ReadLine(), out valeur);

                if (!ok)
                {
                    Console.WriteLine("   (!) Erreur : une valeur numérique est attendue.");
                }

            } while (!ok);

            return valeur;
        }

        public static string LireTexte(string message)
        {
            // Cette méthode empêche la saisie de chaînes vides ou composées uniquement d’espaces
            string valeur;

            do
            {
                Console.Write(message);
                valeur = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(valeur))
                {
                    Console.WriteLine("   (!) Erreur : ce champ est obligatoire.");
                }

            } while (string.IsNullOrWhiteSpace(valeur));

            return valeur;
        }
    }
}