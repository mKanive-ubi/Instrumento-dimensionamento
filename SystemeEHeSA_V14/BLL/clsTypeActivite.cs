using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;

namespace BLL
{
    public class clsTypeActivite
    {
        private clsconnection M = new clsconnection();

        private Int32 m_IdTypeActivite;
        private String m_Description;
        private Decimal m_Prix;

        public Decimal Prix
        {
            get { return m_Prix; }
            set { m_Prix = value; }
        }


        public Int32 IdTypeActivite
        {
            get { return m_IdTypeActivite; }
            set { m_IdTypeActivite = value; }
        }

        public String Description
        {
            get { return m_Description; }
            set { m_Description = value; }
        }

        public DataTable Lister()
        {
            return M.Lister("ListerTypeActivite", null);
        }

        public String RegistrerTypeActivite()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@Descrition", m_Description));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("RegistrerTypeActivite", ref lst);
                Messaje = lst[1].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }

        public DataTable TrouverTypeActivite(String objDescription)
        {
            List<clsParametro> lst = new List<clsParametro>();
            DataTable dt = new DataTable();
            try
            {
                lst.Add(new clsParametro("@Donnes", objDescription));
                return dt = M.Lister("TrouverTypeActivite", lst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public String ActualiserTypeActivite()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@Description", m_Description));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("ActualiserTypeActivite", ref lst);
                Messaje = lst[2].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }

    }
}
