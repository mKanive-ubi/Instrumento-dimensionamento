using BLL.DS2TableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class BLLDevis
    {
        private static Devis1TableAdapter adaptateur = new Devis1TableAdapter();

        public static int InsertDevis(DateTime Date, Decimal Total)
        {
            return (int)adaptateur.InsertDevis(Date, Total);
        }

    }
}
