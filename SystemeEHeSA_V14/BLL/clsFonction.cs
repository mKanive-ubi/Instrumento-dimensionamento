using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;

namespace BLL
{
    public class clsFonction
    {
        private clsconnection M = new clsconnection();

        Int32 m_IdFonction;
        String m_NomFonction;

        public Int32 IdFonction
        {
            get { return m_IdFonction; }
            set { m_IdFonction = value; }
        }

        public String NomFonction
        {
            get { return m_NomFonction; }
            set { m_NomFonction = value; }
        }

        public DataTable Listar()
        {
            return M.Lister("ListerFonction", null);
        }

        public String RegistreFonction()
        {
            String Messaje = "";
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@NomFonction", m_NomFonction));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("RegistreFonction", ref lst);
                Messaje = lst[1].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }

        public String ActualiserFonction()
        {
            String Messaje = "";
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@IdFonction", m_IdFonction));
                lst.Add(new clsParametro("@NomFonction", m_NomFonction));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 100));
                M.ExecuterSP("ActualiserFonction", ref lst);
                Messaje = lst[2].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }

        public DataTable TrouverFonction(String objNomFonction)
        {
            DataTable dt = new DataTable();
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@NomFonction", objNomFonction));
                return dt = M.Lister("TrouverFonction", lst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
