using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Coach
    {
        // ROLE DE LA CLASSE
        // Cette classe représente l'entité "Coach" du modèle (et la table Coach en base)
        // Elle sert principalement de conteneur de données (nom, prénom, spécialité, téléphone)
        //
        // Dans l'application, elle est utilisée lors de l'ajout d'un coach : on collecte les informations en console, on crée un objet Coach, puis on le sauvegarde en base

        // PROPRIETES
        // Les propriétés permettent d'encapsuler les informations du coach
        // L'utilisation de { get; set; } simplifie la lecture/écriture dans le code
        public int Id { get; set; } // Identifiant en base (clé primaire)
        public string Nom { get; set; } // Nom du coach
        public string Prenom { get; set; } // Prénom du coach
        public string Specialite { get; set; } // Domaine (musculation, yoga, etc.)
        public string Telephone { get; set; } // Numéro de contact

        // CONSTRUCTEUR
        // Constructeur "métier" : permet de créer un coach à partir des infos saisies
        public Coach(string nom, string prenom, string spe, string tel)
        {
            this.Nom = nom;
            this.Prenom = prenom;
            this.Specialite = spe;
            this.Telephone = tel;
        }
    }
}
