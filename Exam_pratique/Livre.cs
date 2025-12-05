using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_pratique
{
    class Livre : Document
    {
        public int Nb_page { get; set; }

        public Livre(string titre, string auteur, int annee, int nb_page) : base(titre, auteur, annee)
        {
            this.Nb_page = nb_page;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine("le titre de livre est : " + this.Titre );
            Console.WriteLine("l'auteur  est : " + this.Auteur + "\n");
            Console.WriteLine("L'annee de redaction du livre est : " + this.Annee );
            Console.WriteLine("le nombre de page de ce livre est : " + this.Nb_page );
        }
    }
}
