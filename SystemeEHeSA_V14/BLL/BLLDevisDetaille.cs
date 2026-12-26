using BLL.DS2TableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class BLLDevisDetaille
    {
        public static DevisDetailleTableAdapter adaptateur = new DevisDetailleTableAdapter();

        public static void InsertDevisDetaille(int IDDevis, int IDActiviteDevis, string Descrition, decimal Prix, float Quantite)
        {
            adaptateur.InsertDevisDetaille(IDDevis, IDActiviteDevis, Descrition, Prix, Quantite);
        
        }
    }
}
