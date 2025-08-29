using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Data;
using SistemaDeVendas.Model;
using SistemaDeVendas.Repositorios.Interface;

namespace SistemaDeVendas.Repositorios
{
    public class PedidoProdutoRepositorio : IPedidoProdutoRepositorio
    {
        private readonly VendasDbContext _dbContext;

        public PedidoProdutoRepositorio(VendasDbContext vendasdbContext)
        {
            _dbContext = vendasdbContext;
        }

        public async Task<PedidoProdutoModel> Adicionar(PedidoProdutoModel pedidoproduto)
        {
            await _dbContext.PedidosProdutos.AddAsync(pedidoproduto);
            await _dbContext.SaveChangesAsync();

            return pedidoproduto;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoProdutoModel pedidoprodutoPorId = await BuscarPorId(id);

            if (pedidoprodutoPorId == null)
            {
                throw new Exception($"Pedido Produto do Id: {id} não foi encontrado.");
            }

            _dbContext.PedidosProdutos.Remove(pedidoprodutoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidoProdutoModel> Atualizar(PedidoProdutoModel pedidoproduto, int id)
        {
            PedidoProdutoModel pedidoprodutoPorId = await BuscarPorId(id);

            if (pedidoprodutoPorId == null)
            {
                throw new Exception($"Pedido do Produto do Id: {id} não foi encontrado.");
            }

            pedidoprodutoPorId.ProdutoId = pedidoproduto.ProdutoId;
            pedidoprodutoPorId.PedidoId = pedidoproduto.PedidoId;
            pedidoprodutoPorId.Quantidade = pedidoproduto.Quantidade;

            _dbContext.PedidosProdutos.Update(pedidoprodutoPorId);
            await _dbContext.SaveChangesAsync();

            return pedidoprodutoPorId;
        }

        public async Task<PedidoProdutoModel> BuscarPorId(int id)
        {
            return await _dbContext.PedidosProdutos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoProdutoModel>> BuscarTodosPedidosProdutos()
        {
            return await _dbContext.PedidosProdutos.ToListAsync();
        }
    }
}
