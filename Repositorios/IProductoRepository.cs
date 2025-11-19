using System.Collections.Generic;
using InventarioPOE.Clases;

namespace InventarioPOE.Repositorios
{
    public interface IProductoRepository
    {
        
        void Add(Producto entidad);

       
        List<Producto> GetAll();

        
        Producto GetByCodigo(string codigo);

       
        Producto GetById(int id);

       
        bool Update(Producto entidad);
    }
}
