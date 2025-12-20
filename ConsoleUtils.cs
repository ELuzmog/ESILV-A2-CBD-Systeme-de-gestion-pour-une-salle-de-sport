using System;

namespace A2_CBD_Projet
{
    class ConsoleUtils
    {
        // Affiche un titre encadré et centré
        public static void AfficherTitre(string titre)
        {
            Console.Clear();
            string bordure = new string('=', 60);

            // Calcul pour centrer le texte sans mathématiques complexes
            int longueur = titre.Length;
            int espacesTotal = 60 - longueur;
            int espacesGauche = espacesTotal / 2;

            // Création de la marge
            string marge = new string(' ', espacesGauche);

            Console.WriteLine(bordure);
            // Concaténation classique (+)
            Console.WriteLine(marge + titre.ToUpper());
            Console.WriteLine(bordure);
            Console.WriteLine();
        }

        public static void Ligne()
        {
            Console.WriteLine(new string('-', 60));
        }

        // Affiche un entête de tableau
        public static void AfficherEnteteTableau(string formatString, params object[] colonnes)
        {
            Ligne();
            // Utilisation de String.Format classique au lieu de $
            Console.WriteLine(String.Format(formatString, colonnes));
            Ligne();
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine(">>> Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        public static int LireEntier(string message)
        {
            int valeur;
            bool ok;
            do
            {
                Console.Write(message);
                ok = int.TryParse(Console.ReadLine(), out valeur);
                if (!ok)
                {
                    Console.WriteLine("   (!) Erreur : Veuillez entrer un nombre entier.");
                }
            } while (!ok);
            return valeur;
        }

        public static string LireTexte(string message)
        {
            string valeur;
            do
            {
                Console.Write(message);
                valeur = Console.ReadLine();
                // IsNullOrWhiteSpace est autorisé (c'est une méthode string, pas un opérateur ?)
                if (string.IsNullOrWhiteSpace(valeur))
                {
                    Console.WriteLine("   (!) Erreur : Ce champ ne peut pas être vide.");
                }
            } while (string.IsNullOrWhiteSpace(valeur));
            return valeur;
        }
    }
}