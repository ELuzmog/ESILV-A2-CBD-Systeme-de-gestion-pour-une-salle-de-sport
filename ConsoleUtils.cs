using System;

namespace A2_CBD_Projet
{
    class ConsoleUtils
    {
        // Ligne de séparation pour aérer l'interface
        public static void Ligne()
        {
            // Simple confort visuel pour que la console soit plus lisible
            Console.WriteLine("----------------------------------------");
        }

        // Pause standard
        public static void Pause()
        {
            // On force une pause avant de retourner au menu, sinon l'utilisateur n'a pas le temps de lire le résultat
            Console.WriteLine();
            Console.WriteLine("Appuyez sur une touche pour continuer...");
            Console.ReadKey();
        }

        // Lecture sécurisée d'un entier
        public static int LireEntier(string message)
        {
            // Problème classique en console : si on fait int.Parse() directement et que l'utilisateur tape "abc", le programme plante
            // Solution : int.TryParse() + boucle -> on redemande tant que ce n'est pas correct
            int valeur;
            bool ok;

            do
            {
                Console.Write(message);
                ok = int.TryParse(Console.ReadLine(), out valeur);

                if (!ok)
                {
                    Console.WriteLine("Entrée invalide : Veuillez entrer un nombre");
                }

            } while (!ok);

            return valeur;
        }

        // Lecture non vide
        public static string LireTexte(string message)
        {
            // Même logique : en console, on veut éviter les champs vides (nom, email, login, etc.)
            // Donc on boucle tant que c'est vide ou composé d'espaces
            string valeur;

            do
            {
                Console.Write(message);
                valeur = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(valeur))
                {
                    Console.WriteLine("Champ obligatoire : veuillez réessayer");
                }

            } while (string.IsNullOrWhiteSpace(valeur));

            return valeur;
        }
    }
}