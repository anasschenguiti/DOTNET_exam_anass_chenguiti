using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_pratique
{
    abstract class  Document
    {
        public Guid id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }

        public Document(string titre,string auteur, int annee)
        {
            this.id = Guid.NewGuid();
            this.Titre = titre;
            this.Auteur = auteur;
            this.Annee = annee;
        }

        public abstract void AfficherDetails();
    }
}
