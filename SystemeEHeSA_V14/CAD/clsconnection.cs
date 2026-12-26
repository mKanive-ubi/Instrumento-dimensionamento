using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace CAD
{
    public class clsconnection
    {
        public SqlConnection conexion = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=EHeSA_BD1;");

        public void Connecter() {
            if (conexion.State == ConnectionState.Closed)
                conexion.Open();
        }

        public void Deconnecter()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
        }

        public DataTable Lister(String NomeSP, List<clsParametro> lst)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da;
            try
            {
                Connecter();
                da = new SqlDataAdapter(NomeSP, conexion);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                if (lst != null)
                {
                    for (int i = 0; i < lst.Count; i++)
                    {
                        da.SelectCommand.Parameters.AddWithValue(lst[i].Nome, lst[i].Valeur);
                    }
                }
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            Deconnecter();
            return dt;
        }

        public void ExecuterSP(String NomeSP, ref List<clsParametro> lst)
        {
            SqlCommand cmd;
            try
            {
                Connecter();
                cmd = new SqlCommand(NomeSP, conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                if (lst != null)
                {
                    for (int i = 0; i < lst.Count; i++)
                    {
                        if (lst[i].Endroit == ParameterDirection.Input)
                            cmd.Parameters.AddWithValue(lst[i].Nome, lst[i].Valeur);
                        if (lst[i].Endroit == ParameterDirection.Output)
                            cmd.Parameters.Add(lst[i].Nome, lst[i].TypeDonnee, lst[i].Mesure).Direction = ParameterDirection.Output;
                    }
                    cmd.ExecuteNonQuery();
                    for (int i = 0; i < lst.Count; i++)
                    {
                        if (cmd.Parameters[i].Direction == ParameterDirection.Output)
                            lst[i].Valeur = cmd.Parameters[i].Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            Deconnecter();
        }

    }
}
