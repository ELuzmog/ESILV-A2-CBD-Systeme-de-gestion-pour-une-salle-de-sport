using System;
using System.Collections.Generic;
using System.Text;

namespace A2_CBD_Projet
{
    public class Cours
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Description { get; set; }
        public string Horaire { get; set; }
        public int CapaciteMax { get; set; }
        public int IdCoach { get; set; }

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
