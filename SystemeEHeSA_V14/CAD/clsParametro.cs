using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace CAD
{
    public class clsParametro
    {
        private String m_Nome;
        private Object m_Valeur;
        private SqlDbType m_TypeDonnee;
        private ParameterDirection m_Endroit;
        private int m_Mesure;

        public String Nome
        {
            get { return m_Nome; }
            set { m_Nome = value; }
        }

        public Object Valeur
        {
            get { return m_Valeur; }
            set { m_Valeur = value; }
        }

        public SqlDbType TypeDonnee
        {
            get { return m_TypeDonnee; }
            set { m_TypeDonnee = value; }
        }


        public ParameterDirection Endroit
        {
            get { return m_Endroit; }
            set { m_Endroit = value; }
        }


        public int Mesure
        {
            get { return m_Mesure; }
            set { m_Mesure = value; }
        }

        public clsParametro(String objNome, Object objValeur)
        {
            m_Nome = objNome;
            m_Valeur = objValeur;
            m_Endroit = ParameterDirection.Input;
        }

        public clsParametro(String objNome, Object objValeur, SqlDbType objTypeDonnee, ParameterDirection objEndroit, int objMesure)
        {
            m_Nome = objNome;
            m_Valeur = objValeur;
            m_TypeDonnee = objTypeDonnee;
            m_Endroit = objEndroit;
            m_Mesure = objMesure;
        }

    }
}
