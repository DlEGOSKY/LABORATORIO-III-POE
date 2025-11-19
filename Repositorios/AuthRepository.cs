using System;
using System.Configuration;
using System.Data.SqlClient;

namespace InventarioPOE.Repositorios
{
    public class AuthRepository
    {
        private readonly string _cadena;

        public AuthRepository()
        {
            _cadena = ConfigurationManager
                .ConnectionStrings["conexionBD"]
                .ConnectionString;
        }

        public bool Login(string usuario, string clavePlano)
        {
            using (var cn = new SqlConnection(_cadena))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT COUNT(1)
                    FROM Usuarios
                    WHERE Usuario = @user
                      AND ClaveHash = HASHBYTES('SHA2_256', @pass);";

                cmd.Parameters.AddWithValue("@user", usuario);
                cmd.Parameters.AddWithValue("@pass", clavePlano);

                cn.Open();
                var result = (int)cmd.ExecuteScalar();
                return result > 0;
            }
        }
    }
}
