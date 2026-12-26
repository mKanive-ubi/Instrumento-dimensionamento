using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EngenhariaHidraulicaESA
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static int Evento;

        public static int IdFonction;
        public static int IdFonctionnaire;

        public static int IdFuncionnaireLogue;

        public static double surface;
        public static double surface1;

        public static bool printResultE2;

        public static string NomFuncionnaireLogue;

        public static string Consjournaliere, NbreEquivHabit;
        public static string Consjournaliere1, NbreEquivHabit1;

        public static string lameEauNonMesure;
        public static string hauteurLibreNonMesure;
        public static string coucheFiltranteNonMesure;
        public static string coucheTransitionNonMesure;
        public static string coucheDrainageNonMesure;


        public static string lameEauMesure;
        public static string hauteurLibreMesure;
        public static string coucheFiltranteMesure;
        public static string coucheTransitionMesure;
        public static string coucheDrainageMesure;
        public static string surfretenue;


        public static int IdActivite;

        public static String Activite;
        public static String TypeActivite;
        public static String Unite;
        public static Decimal PrixActivite;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());          
        }
    }
}
