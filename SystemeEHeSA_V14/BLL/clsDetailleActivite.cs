using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using CAD;

namespace BLL
{
    public class clsDetailleActivite
    {
        clsconnection M = new clsconnection();

        public Int32 IDActiviteDevis { get; set; }
        //public Int32 IDDevis { get; set; }
        public String Descrition { get; set; }
        public Decimal Quantite { get; set; }
        public Decimal Prix { get; set; }

        public decimal ValeurBrut { get { return Prix * (decimal)Quantite ; } }
        public decimal ValeurNet { get { return Prix * (decimal)Quantite; } }



        public String RegistreDetalheActivite()
        {
            List<clsParametro> lst = new List<clsParametro>();
            String Messaje = "";
            try
            {
                lst.Add(new clsParametro("@IdActivite", IDActiviteDevis));
                //lst.Add(new clsParametro("@IdDevis", IDDevis));
                lst.Add(new clsParametro("@Qte", Quantite));
                lst.Add(new clsParametro("@PUnitaire", Prix));
                lst.Add(new clsParametro("@Descrition", Descrition));
                lst.Add(new clsParametro("@Messaje", "", SqlDbType.VarChar, ParameterDirection.Output, 100));
                M.ExecuterSP("RegistreDetalheActivite", ref lst);
                Messaje = lst[6].Valeur.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Messaje;
        }
    
    }
}
