using Microsoft.Data.SqlClient;
using RepoDb;
using System;
using System.Configuration;

namespace InventarioPOE.UoW
{
    public class UnitOfWork : IDisposable
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;

        public UnitOfWork()
        {
           
            GlobalConfiguration.Setup().UseSqlServer();

            var cadena = ConfigurationManager
                .ConnectionStrings["conexionBD"].ConnectionString;

            _connection = new SqlConnection(cadena);
            _connection.Open();
        }

        public SqlConnection Connection => _connection;
        public SqlTransaction Transaction => _transaction;

        public void Begin()
        {
            if (_transaction == null)
                _transaction = _connection.BeginTransaction();
        }

        public void Commit()
        {
            _transaction?.Commit();
            _transaction = null;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}
