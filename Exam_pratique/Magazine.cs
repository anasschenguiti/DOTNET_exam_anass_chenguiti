using System;
using System.Collections.Generic;
using System.Text;

namespace Exam_pratique
{
    class Magazine : Document
    {
        public int Numero { get; set; }
        public Magazine(string titre, string auteur, int annee, int nombre) : base(titre, auteur, annee)
        {
            this.Numero = nombre;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine("le titre de magazine est : " + this.Titre  );
            Console.WriteLine("l'auteur de magazine est :" + this.Auteur );
            Console.WriteLine("L'annee de redaction de magazine est : " + this.Annee );
            Console.WriteLine("le numero de magazine est" + this.Numero );
        }

        

       
    }
}
