using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
namespace SistemaReparaciones.Data
{
    /// Ejecuta procedimientos almacenados.
    public static class Database
    {
        private static string Cs
        {
            get { return ConfigurationManager.ConnectionStrings["Default"].ConnectionString; }
        }

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        private static SqlCommand Cmd(SqlConnection cn, string sp, SqlParameter[] ps)
        {
            var cmd = new SqlCommand(sp, cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(ps);
            return cmd;
        }

        public static List<T> Listar<T>(string sp, Func<SqlDataReader, T> mapa, params SqlParameter[] ps)
        {
            var lista = new List<T>();
            using (var cn = new SqlConnection(Cs))
            using (var cmd = Cmd(cn, sp, ps))
            {
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) lista.Add(mapa(rd));
                }
            }
            return lista;
        }

        public static int Ejecutar(string sp, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cs))
            using (var cmd = Cmd(cn, sp, ps))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Escalar(string sp, params SqlParameter[] ps)
        {
            using (var cn = new SqlConnection(Cs))
            using (var cmd = Cmd(cn, sp, ps))
            {
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
