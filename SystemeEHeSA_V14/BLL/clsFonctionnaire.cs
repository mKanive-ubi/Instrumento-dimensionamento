using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;

namespace BLL
{
    public class clsFonctionnaire
    {
        private clsconnection M = new clsconnection();

        public Int32 IdFonctionnaire { get; set; }
        public Int32 IdFonction { get; set; }
        public String NomFonctionnaire { get; set; }

        public String RegistreFonctionnaire()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@IdFonctionnaire", IdFonctionnaire));
                lst.Add(new clsParametro("@NomFonctionnaire", NomFonctionnaire));
                lst.Add(new clsParametro("@IdFonction", IdFonction));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 100));
                M.ExecuterSP("RegistreFonctionnaire", ref lst);
                return Messaje = lst[3].Valeur.ToString();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListeFonctionnaire()
        {
            return M.Lister("ListeFonctionnaire", null);
        }

        public String CreerFonctionnaire()
        {
            List<clsParametro> lst = new List<clsParametro>();
            int objIdFonctionnaire;
            try
            {
                lst.Add(new clsParametro("@IdFonctionnaire", "", SqlDbType.Int, ParameterDirection.Output, 4));
                M.ExecuterSP("CreerFonctionnaire", ref lst);
                objIdFonctionnaire = Convert.ToInt32(lst[0].Valeur.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Convert.ToString(objIdFonctionnaire);
        }

        public DataTable TrouverFonctionnaire(String objDonnes)
        {
            DataTable dt = new DataTable();
            List<clsParametro> lst = new List<clsParametro>();
            lst.Add(new clsParametro("@Donnes", objDonnes));
            return dt = M.Lister("TrouverFonctionnaire", lst);
        }


    }
}
