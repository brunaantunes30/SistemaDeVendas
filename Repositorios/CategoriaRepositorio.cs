using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Data;
using SistemaDeVendas.Model;
using SistemaDeVendas.Repositorios.Interface;

namespace SistemaDeVendas.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly VendasDbContext _dbContext;
        public CategoriaRepositorio(VendasDbContext vendasdbContext)
        {
            _dbContext = vendasdbContext;
        }
        public async Task<CategoriaModel> Adicionar(CategoriaModel categoria)
        {
            await _dbContext.Categorias.AddAsync(categoria);
            await _dbContext.SaveChangesAsync();

            return categoria;
        }

        public async Task<bool> Apagar(int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception($"Categoria do Id: {id} não foi encontrado.");
            }
            _dbContext.Categorias.Remove(categoriaPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriaModel> Atualizar(CategoriaModel categoria, int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception($"Categoria do Id: {id} não foi encontrado.");
            }

            categoriaPorId.Nome = categoria.Nome;
            categoriaPorId.Status = categoria.Status;

            _dbContext.Categorias.Update(categoriaPorId);
            await _dbContext.SaveChangesAsync();

            return categoriaPorId;
        }

        public async Task<CategoriaModel> BuscarPorId(int id)
        {
            return await _dbContext.Categorias.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<CategoriaModel>> BuscarTodasCategorias()
        {
            return await _dbContext.Categorias.ToListAsync();
        }
    }
}
