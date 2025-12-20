using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Membre
    {
        // ROLE DE LA CLASSE
        // Cette classe représente l'entité "Membre" du modèle (et la table Membre en base)
        // Elle permet de regrouper les informations d'un membre (inscription, affichage admin, etc.)
        //
        // Dans l'application, l'objet Membre sert notamment :
        // - à stocker une demande d'inscription (statut en_attente)
        // - à afficher une "fiche membre" en mode admin lors de la validation/refus
        //
        // Remarque :
        // Le statut d'inscription n'apparaît pas ici comme propriété, car l'objet est utilisé principalement pour la saisie/affichage. La gestion de statut se fait côté SQL

        // PROPRIETES
        public int Id { get; set; } // Identifiant en base (clé primaire)
        public string Nom { get; set; } // Nom
        public string Prenom { get; set; } // Prénom
        public string Email { get; set; } // Email (souvent unique en base)
        public string Telephone { get; set; } // Téléphone
        public string Adresse { get; set; } // Adresse
        public string MotDePasse { get; set; } // Mot de passe (simple pour le projet)

        // CONSTRUCTEUR
        // Constructeur utilisé lors de l'inscription ou lors du chargement d'un membre depuis la base
        // L'Id est généralement affecté après lecture en base (r.GetInt32(0)) ou après insertion
        public Membre(string nom, string prenom, string email, string tel, string adr, string mdp)
        {
            this.Nom = nom;
            this.Prenom = prenom;
            this.Email = email;
            this.Telephone = tel;
            this.Adresse = adr;
            this.MotDePasse = mdp;
        }
    }
}
