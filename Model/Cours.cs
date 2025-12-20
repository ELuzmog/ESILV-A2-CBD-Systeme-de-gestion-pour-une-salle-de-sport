using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Cours
    {
        // ROLE DE LA CLASSE
        // Cette classe représente l'entité "Cours" du modèle (et la table Cours en base)
        // Elle regroupe les attributs utiles : nom, description, horaire, capacité max, et le coach associé
        //
        // L'objet est surtout utile pour structurer les données lors de l'ajout d'un cours ou si l'on souhaite plus tard manipuler des listes de cours en mémoire

        // PROPRIETES
        public int Id { get; set; } // Identifiant en base (clé primaire)
        public string Nom { get; set; } // Nom du cours
        public string Description { get; set; } // Description textuelle du cours
        public string Horaire { get; set; } // Horaire sous forme texte (ex: "Mardi 14h30")
        public int CapaciteMax { get; set; } // Capacité maximale des participants
        public int IdCoach { get; set; } // Coach responsable (clé étrangère)

        // CONSTRUCTEUR
        // Constructeur "métier" utilisé pour instancier un cours à partir des données saisies
        public Cours(string nom, string desc, string horaire, int cap, int idc)
        {
            this.Nom = nom;
            this.Description = desc;
            this.Horaire = horaire;
            this.CapaciteMax = cap;
            this.IdCoach = idc;
        }
    }
}
