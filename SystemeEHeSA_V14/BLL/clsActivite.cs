using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;
using BLL.DS2TableAdapters;

namespace BLL
{
    public class clsActivite
    {
        private clsconnection M = new clsconnection();

        private Int32 m_IdA;
        private Int32 m_IdTypeActivite;
        private String m_Designation;
        private String m_Unite;
        private Decimal m_Prix;
        private String m_Observation;

        private static ActiviteDevisTableAdapter adaptateur = new ActiviteDevisTableAdapter();

        public String Observation
        {
            get { return m_Observation; }
            set { m_Observation = value; }
        }

        public Decimal Prix
        {
            get { return m_Prix; }
            set { m_Prix = value; }
        }


        public Int32 IdA
        {
            get { return m_IdA; }
            set { m_IdA = value; }
        }

        public Int32 IdTypeActivite
        {
            get { return m_IdTypeActivite; }
            set { m_IdTypeActivite = value; }
        }

        public String Designation
        {
            get { return m_Designation; }
            set { m_Designation = value; }
        }        

        public String Unite
        {
            get { return m_Unite; }
            set { m_Unite = value; }
        }

        public DataTable Lister()
        {
            return M.Lister("ListeActivite", null);
        }

        public DataTable RechercheActivite(String objDonnees)
        {
            DataTable dt = new DataTable();
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@Donnees", objDonnees));
                dt = M.Lister("FiltrerDonnesActivite", lst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public String RegistrerActivite()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";

            try
            {
                lst.Add(new clsParametro("@Descrition", m_Designation));
                lst.Add(new clsParametro("@IdTypeActivite", m_IdTypeActivite));
                lst.Add(new clsParametro("@Prix", m_Prix));
                lst.Add(new clsParametro("@Unite", m_Unite));
                lst.Add(new clsParametro("@Observation", m_Observation));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("RegistreActivite", ref lst);
                Messaje = lst[5].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }
        public String ActualizerActivite()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";

            try
            {
                lst.Add(new clsParametro("@IdA", m_IdA));
                lst.Add(new clsParametro("@Designation", m_Designation));
                lst.Add(new clsParametro("@IdTypeActivite", m_IdTypeActivite));
                lst.Add(new clsParametro("@Prix", m_Prix));
                lst.Add(new clsParametro("@Unite", m_Unite));
                lst.Add(new clsParametro("@Observation", m_Observation));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("ActualizerActivite", ref lst);
                Messaje = lst[4].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }

        public static clsActivite GetActiviteByIDActivite(int IDActiviteDevis)
        {
            clsActivite myActivite = null;
            DS2.ActiviteDevisDataTable myTable = adaptateur.GetActiviteByIDActivite(IDActiviteDevis);
            if (myTable.Rows.Count == 0) return myActivite;

            DS2.ActiviteDevisRow myRegistre = (DS2.ActiviteDevisRow)myTable.Rows[0];
            myActivite = new clsActivite();

            myActivite.Designation = myRegistre.Descrition;
            myActivite.IdTypeActivite = myRegistre.IDTypeActivite;
            myActivite.Prix = myRegistre.Prix;
            myActivite.Unite = myRegistre.Unite;
            myActivite.IdA = myRegistre.IDActiviteDevis;
            myActivite.Observation = myRegistre.Notes;
            return myActivite;
        }

        public  void UpdateActiviteDevis( string Descrition, int IDTypeActivite, decimal Prix, string Notes,string Unite, int IDActiviteDevis)
        {
            adaptateur.UpdateActiviteDevis(Descrition, IDTypeActivite, Prix, Notes, Unite, IDActiviteDevis);
        }
    }
}
