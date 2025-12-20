using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Membre
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
        public string MotDePasse { get; set; }

        // Constructeur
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
