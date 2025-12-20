using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Coach
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Specialite { get; set; }
        public string Telephone { get; set; }

        public Coach(string nom, string prenom, string spe, string tel)
        {
            this.Nom = nom;
            this.Prenom = prenom;
            this.Specialite = spe;
            this.Telephone = tel;
        }
    }
}
