using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Text;
using System.IO;

namespace Exam_pratique
{
    class Bibliotheque
    {
        List<Document> documents = new List<Document>();

        public void AjouterDocument(Document d)
        {
            documents.Add(d);
        }

        public void SupprimerDocument(Guid id)
        {
            try
            {
                bool trouvé = false;

                foreach (var doc in documents)
                {
                    if (doc.id == id)
                    {
                        documents.Remove(doc);
                        trouvé = true;
                        Console.WriteLine($"Document {id} supprimé avec succès.");
                        break;
                    }
                }

                if (!trouvé)
                {
                    throw new DocumentNonTrouveException($"Le document avec l'ID {id} n'a pas été trouvé.");
                }
            }
            catch (DocumentNonTrouveException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void Rechercher(string motCle)
        {
            bool trouvé = false;
            foreach (var doc in documents)
            {
                if (doc.Titre == motCle || doc.Auteur == motCle)
                {
                    doc.AfficherDetails();
                    trouvé = true;
                }
            }

            if (!trouvé)
            {
                throw new DocumentNonTrouveException($"Le document n'existe pas dans la bibliotheque");
            }
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("📭 Aucun document dans la bibliothèque.");
                return;
            }

            foreach (var doc in documents)
            {
                doc.AfficherDetails();
                Console.WriteLine("---");
            }
        }

        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Create))
                using (StreamWriter sw = new StreamWriter(fs))
                {

                    sw.WriteLine("Type;ID;Titre;Auteur;Annee;ProprieteSpecifique");

                    foreach (var doc in documents)
                    {
                        if (doc is Livre livre)
                        {
                            string ligneCSV = $"Livre;{livre.id};{livre.Titre};{livre.Auteur};{livre.Annee};{livre.Nb_page}";
                            sw.WriteLine(ligneCSV);
                        }
                        else if (doc is Magazine magazine)
                        {
                            string ligneCSV = $"Magazine;{magazine.id};{magazine.Titre};{magazine.Auteur};{magazine.Annee};{magazine.Numero}";
                            sw.WriteLine(ligneCSV);
                        }
                        else if (doc is DocumentPDF pdf)
                        {
                            string ligneCSV = $"DocumentPDF;{pdf.id};{pdf.Titre};{pdf.Auteur};{pdf.Annee};{pdf.TailleEnMo}";
                            sw.WriteLine(ligneCSV);
                        }
                    }
                }
                Console.WriteLine($" Sauvegarde réussie dans : {cheminFichier}");
                Console.WriteLine($" {documents.Count} document(s) sauvegardé(s)");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erreur d'accès au fichier : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur inattendue est survenue lors de la sauvegarde : {ex.Message}");
            }
        }

        public void Charger(string cheminFichier)
        {
            try
            {
                int compteur = 0;
                using (StreamReader sr = new StreamReader(cheminFichier))
                {
                    string ligne;

                    // Skip the header line
                    ligne = sr.ReadLine();

                    while ((ligne = sr.ReadLine()) != null)
                    {
                        try
                        {
                            string[] data = ligne.Split(';');

                            if (data.Length < 6)
                                throw new FormatException("Format CSV incorrect - pas assez de colonnes.");

                            string typeDoc = data[0];
                            Guid id = Guid.Parse(data[1]);
                            string titre = data[2];
                            string auteur = data[3];
                            int annee = int.Parse(data[4]);

                            Document doc = null;
                            switch (typeDoc)
                            {
                                case "Livre":
                                    int nbPages = int.Parse(data[5]);
                                    doc = new Livre(titre, auteur, annee, nbPages);
                                    doc.id = id; 
                                    break;

                                case "Magazine":
                                    int numero = int.Parse(data[5]);
                                    doc = new Magazine(titre, auteur, annee, numero);
                                    doc.id = id; 
                                    break;

                                case "DocumentPDF":
                                    int taille = int.Parse(data[5]);
                                    doc = new DocumentPDF(titre, auteur, annee, taille);
                                    doc.id = id; 
                                    break;

                                default:
                                    throw new Exception($"Type de document inconnu : {typeDoc}");
                            }

                            if (doc != null)
                            {
                                documents.Add(doc);
                                compteur++;
                            }
                        }
                        catch (FormatException fe)
                        {
                            Console.WriteLine($" Ligne ignorée (format incorrect) : {fe.Message}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($" Erreur lors du chargement d'une ligne : {ex.Message}");
                        }
                    }
                }

                Console.WriteLine($" Bibliothèque chargée avec succès!");
                Console.WriteLine($" {compteur} document(s) chargé(s)");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($" ERREUR : Fichier non trouvé. {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($" ERREUR d'accès au fichier : {ex.Message}");
            }
        }
    }
}