using System;
using System.Diagnostics;
using System.Threading;

namespace Seance13_Pasaoglu_Luka
{
    class Program
    {
        static int iCommun = 0;
        const int N = 500;

        static object monVerrou = new object();
        static Mutex monMutex = new Mutex();
        static ReaderWriterLock monRWL = new ReaderWriterLock();

        static void Main(string[] args)
        {
            if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1)
            {
                Console.WriteLine("Déjà ouvert ! Je me ferme.");
                return;
            }

            Console.WriteLine("--- ETAPE 1 : LE BLOC-NOTES ---");

            Console.WriteLine("Lancement de Notepad...");
            Process.Start("notepad.exe");

            Process blocNote = new Process();
            blocNote.StartInfo.FileName = "notepad.exe";
            blocNote.Start();

            Console.WriteLine("Notepad est ouvert. Appuie sur Entrée pour le tuer.");
            Console.ReadLine();

            if (!blocNote.HasExited)
            {
                blocNote.Kill();
                blocNote.WaitForExit();

                TimeSpan tempsPassage = blocNote.ExitTime - blocNote.StartTime;
                Console.WriteLine("Temps d'ouverture : " + tempsPassage.TotalSeconds + " secondes.");
            }

            Console.WriteLine("\n--- ETAPE 2 : DIALOGUE ---");
            LancerDialogue();

            Console.WriteLine("\n--- ETAPE 3 : LES THREADS (F et G) ---");
            Thread ouvrierF = new Thread(AfficherF);
            Thread ouvrierG = new Thread(AfficherG);

            ouvrierF.Start();
            ouvrierG.Start();

            ouvrierF.Join();
            ouvrierG.Join();

            Console.WriteLine("\n\n--- ETAPE 4 : LES VERROUS ---");
            TesterVerrous();

            Console.WriteLine("\nC'est fini ! Appuie sur une touche.");
            Console.ReadKey();
        }

        static void LancerDialogue()
        {
            Process robot = new Process();
            robot.StartInfo.FileName = @"C:\Users\lukap\Desktop\Informatique_IS\IS2\Q2\Programmation\Séance13\Seance13_PageSecondaire_Pasaoglu_Luka\bin\Debug\net8.0\Seance13_PageSecondaire_Pasaoglu_Luka.exe";
            robot.StartInfo.UseShellExecute = false;
            robot.StartInfo.RedirectStandardInput = true;
            robot.StartInfo.RedirectStandardOutput = true;
            robot.Start();

            robot.StandardInput.WriteLine("Pasaoglu");
            robot.StandardInput.WriteLine("Luka");

            string reponse = robot.StandardOutput.ReadLine();
            Console.WriteLine("Le robot a dit : " + reponse);
        }

        static void AfficherF()
        {
            for (int i = 0; i < N; i++) Console.Write("F".PadRight(8));
        }
        static void AfficherG()
        {
            for (int i = 0; i < N; i++) Console.Write("G".PadRight(8));
        }

        static void TesterVerrous()
        {
            Thread t1 = new Thread(AjouterAvecLock);
            Thread t2 = new Thread(AjouterAvecLock);
            t1.Start(); t2.Start();
            t1.Join(); t2.Join();
            Console.WriteLine("Fin du test de verrou.");
        }

        static void AjouterAvecLock()
        {
            for (int i = 0; i < 10; i++)
            {
                lock (monVerrou)
                {
                    Console.WriteLine("iCommun est à : " + iCommun);
                    iCommun++;
                }
            }
        }
    }
}