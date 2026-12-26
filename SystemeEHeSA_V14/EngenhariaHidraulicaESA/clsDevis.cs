using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CAD;

namespace EngenhariaHidraulicaESA
{
    public class clsDevis
    {
        clsconnection M = new clsconnection();

       public int IdDevis { get; set; }
       public Decimal Qte { get; set; }
       public string Activite { get; set; }
       public decimal PrixDevis{ get; set; }
       public int IdActivite { get; set; }
       public decimal SousTotal { get; set; }

       public clsDevis() {
           Qte = 0;
           Activite = "";
           PrixDevis = 0;
           IdDevis = 0;
           IdActivite = 0;
           SousTotal = 0;
       }
       public clsDevis(int objIdDevis,decimal objQte,string objActivite,decimal objPDevis,
           int objIdActivite, decimal objSousTotal){
           IdDevis = objIdDevis;
           Qte =objQte;
           Activite = objActivite;
           PrixDevis = objPDevis;
           IdActivite = objIdActivite;
           SousTotal = objSousTotal;
       }
    }
}
