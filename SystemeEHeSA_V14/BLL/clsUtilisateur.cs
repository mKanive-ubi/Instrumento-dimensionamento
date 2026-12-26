using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;

namespace BLL
{
    public class clsUtilisateur
    {
        private clsconnection M = new clsconnection();

        public int IdFonctionnaire { get; set; }
        public string User { get; set; }
        public string Password { get; set; }

        public String RegistreUtilisateur()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@IdFonctionnaire", IdFonctionnaire));
                lst.Add(new clsParametro("@NomUtilisateur", User));
                lst.Add(new clsParametro("@CleUtilisateur", Password));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("RegistreUtilisateur", ref lst);
                return Messaje = lst[3].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public String InicierSession()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@NomUtilisateur", User));
                lst.Add(new clsParametro("@CleUtilisateur", Password));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 50));
                M.ExecuterSP("InicierSession", ref lst);
                return Messaje = lst[2].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable RetourneDoneesSession(String objUser, String objPassword)
        {
            List<clsParametro> lst = new List<clsParametro>();
            try
            {
                lst.Add(new clsParametro("@NomUtilisateur", objUser));
                lst.Add(new clsParametro("@CleUtilisateur", objPassword));
                return M.Lister("RetourneDoneesSession", lst);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
