using System.Collections.Generic;
using System.Linq;
using InventarioPOE.Clases;
using InventarioPOE.UoW;
using RepoDb;

namespace InventarioPOE.Repositorios
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly UnitOfWork _uow;

        public ProductoRepository(UnitOfWork uow)
        {
            _uow = uow;
        }

        public void Add(Producto entidad)
        {
            
            _uow.Connection.Insert(entidad, transaction: _uow.Transaction);
        }

        public List<Producto> GetAll()
        {
       
            var lista = _uow.Connection.QueryAll<Producto>(transaction: _uow.Transaction);
            return lista.ToList();
        }

        public Producto GetByCodigo(string codigo)
        {
            
            var lista = _uow.Connection.Query<Producto>(
                p => p.Codigo == codigo,
                transaction: _uow.Transaction);

            return lista.FirstOrDefault();
        }

        public Producto GetById(int id)
        {
            
            var lista = _uow.Connection.Query<Producto>(
                p => p.IdProducto == id,
                transaction: _uow.Transaction);

            return lista.FirstOrDefault();
        }

        public bool Update(Producto entidad)
        {
    
            var filas = _uow.Connection.Update(entidad, transaction: _uow.Transaction);
            return filas > 0;
        }
    }
}
