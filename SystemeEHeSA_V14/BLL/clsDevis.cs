using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;
using BLL.DS2TableAdapters;

namespace BLL
{
    public class clsDevis
    {
        private static Devis1TableAdapter adaptateur = new Devis1TableAdapter();
        clsconnection M = new clsconnection();

        public int IdFonctionnaire { get; set; }
        public DateTime DateDevis { get; set; }
        public decimal Total { get; set; }



        public String GenererIdDevis()
        {
            List<clsParametro> lst = new List<clsParametro>();
            int objIdDevis;
            try
            {
                lst.Add(new clsParametro("@IdDevis", "", SqlDbType.Int, ParameterDirection.Output, 4));
                M.ExecuterSP("GenererIdDevis", ref lst);
                objIdDevis = Convert.ToInt32(lst[0].Valeur.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Convert.ToString(objIdDevis);
        }

        public String RegistreDevis()
        {
            String Messaje = "";
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@IdFonctionnaire", IdFonctionnaire));
                lst.Add(new clsParametro("@DateDevis", DateDevis));
                lst.Add(new clsParametro("@Total", Total));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 100));
                M.ExecuterSP("RegistreDevis", ref lst);
                return Messaje = lst[7].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
