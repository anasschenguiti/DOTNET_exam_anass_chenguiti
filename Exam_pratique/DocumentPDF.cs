using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_pratique
{
    class DocumentPDF : Document
    {
        public int TailleEnMo { get; set; }

        public DocumentPDF(string titre, string auteur, int annee, int tailleenmo) : base(titre, auteur, annee)
        {
            this.TailleEnMo = tailleenmo;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine("le titre de PDF est : "+this.Titre);
            Console.WriteLine("le auteur de PDF est : "+this.Auteur);
            Console.WriteLine("l'annee de redaction du PDF est :"+this.Annee);
            Console.WriteLine("le nombre de mot dans le PDF est" + this.TailleEnMo);
        }

        


    }
}
