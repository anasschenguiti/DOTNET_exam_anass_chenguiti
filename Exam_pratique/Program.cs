using Exam_pratique;
using System;
using System.Collections.Generic;
using System.IO;

namespace Examun_DOTNET_CC
{
    public class Program
    {
        private static Bibliotheque maBibliotheque = new Bibliotheque();
        private static Dictionary<string, Action> actions;

        public static void Main(string[] args)
        {
            InitialiserActions();
            BouclePrincipale();
        }

        private static void InitialiserActions()
        {
            actions = new Dictionary<string, Action>
            {
                { "1", AjouterDocument },
                { "2", AfficherDocuments },
                { "3", RechercherDocument },
                { "4", SupprimerDocument },
                { "5", SauvegarderBibliotheque },
                { "6", ChargerBibliotheque }
            };
        }

        private static void BouclePrincipale()
        {
            bool continuer = true;

            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine();

                if (choix == "7")
                {
                    Console.WriteLine("Au revoir !");
                    continuer = false;
                    continue;
                }

                try
                {
                    if (actions.ContainsKey(choix))
                    {
                        actions[choix]();
                    }
                    else
                    {
                        Console.WriteLine("Choix invalide.");
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Une erreur est survenue : {ex.Message}");
                }
            }
        }

        private static void AfficherMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║    Menu Bibliothèque          ║");
            Console.WriteLine("╠════════════════════════════════╣");
            Console.WriteLine("║ 1. Ajouter un document        ║");
            Console.WriteLine("║ 2. Afficher tous les documents║");
            Console.WriteLine("║ 3. Rechercher par mot-clé     ║");
            Console.WriteLine("║ 4. Supprimer un document      ║");
            Console.WriteLine("║ 5. Sauvegarder                ║");
            Console.WriteLine("║ 6. Charger                    ║");
            Console.WriteLine("║ 7. Quitter                    ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.Write("➤ Votre choix : ");
        }

        private static void AjouterDocument()
        {
            var infosBase = DemanderInformationsBase();
            Document doc = CreerDocumentSelenType(infosBase);

            if (doc != null)
            {
                maBibliotheque.AjouterDocument(doc);
                Console.WriteLine("✔ Document ajouté avec succès.");
            }
        }

        private static (string type, string titre, string auteur, int annee) DemanderInformationsBase()
        {
            Console.WriteLine("\n--- Type de document ---");
            Console.WriteLine("1. Livre  |  2. Magazine  |  3. PDF");
            Console.Write("Type : ");
            string type = Console.ReadLine();

            Console.Write("Titre : ");
            string titre = Console.ReadLine();

            Console.Write("Auteur : ");
            string auteur = Console.ReadLine();

            Console.Write("Année : ");
            int annee = int.Parse(Console.ReadLine());

            return (type, titre, auteur, annee);
        }

        private static Document CreerDocumentSelenType((string type, string titre, string auteur, int annee) infos)
        {
            switch (infos.type)
            {
                case "1":
                    Console.Write("Nombre de pages : ");
                    return new Livre(infos.titre, infos.auteur, infos.annee, int.Parse(Console.ReadLine()));

                case "2":
                    Console.Write("Numéro : ");
                    return new Magazine(infos.titre, infos.auteur, infos.annee, int.Parse(Console.ReadLine()));

                case "3":
                    Console.Write("Taille (Mo) : ");
                    return new DocumentPDF(infos.titre, infos.auteur, infos.annee, int.Parse(Console.ReadLine()));

                default:
                    Console.WriteLine("Type invalide.");
                    return null;
            }
        }

        private static void AfficherDocuments()
        {
            Console.WriteLine("\n=== Liste des documents ===");
            maBibliotheque.AfficherTous();
        }

        private static void RechercherDocument()
        {
            Console.Write(" Mot-clé (titre ou auteur) : ");
            maBibliotheque.Rechercher(Console.ReadLine());
        }

        private static void SupprimerDocument()
        {
            Console.Write("🗑 ID du document : ");
            maBibliotheque.SupprimerDocument(Guid.Parse(Console.ReadLine()));
        }

        private static void SauvegarderBibliotheque()
        {
            Console.Write(" Nom du fichier : ");
            string nom = Console.ReadLine();

            // FORCE .txt extension
            if (!nom.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                nom = nom + ".txt";
            }

            Console.WriteLine($" Sauvegarde vers : {nom}");
            maBibliotheque.Sauvegarder(nom);


            if (File.Exists(nom))
            {
                Console.WriteLine($" Fichier créé avec succès!");
                Console.WriteLine($" Emplacement : {Path.GetFullPath(nom)}");
                Console.WriteLine($" Taille : {new FileInfo(nom).Length} octets");
            }
        }

        private static void ChargerBibliotheque()
        {
            Console.Write(" Nom du fichier : ");
            string nom = Console.ReadLine();


            if (!nom.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                nom = nom + ".txt";
            }

            Console.WriteLine($" Chargement de : {nom}");


            if (!File.Exists(nom))
            {
                Console.WriteLine($" Le fichier '{nom}' n'existe pas!");
                Console.WriteLine($" Chemin recherché : {Path.GetFullPath(nom)}");
                Console.WriteLine(" Utilisez d'abord l'option 5 pour sauvegarder.");
                return;
            }

            maBibliotheque.Charger(nom);
        }
    }
}