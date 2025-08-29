using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Data;
using SistemaDeVendas.Model;
using SistemaDeVendas.Repositorios.Interface;

namespace SistemaDeVendas.Repositorios
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly VendasDbContext _dbContext;

        public PedidoRepositorio(VendasDbContext vendasdbContext)
        {
            _dbContext = vendasdbContext;
        }

        public async Task<PedidoModel> Adicionar(PedidoModel pedido)
        {
            await _dbContext.Pedidos.AddAsync(pedido);
            await _dbContext.SaveChangesAsync();

            return pedido;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception($"Pedido do Id: {id} não foi encontrado.");
            }

            _dbContext.Pedidos.Remove(pedidoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidoModel> Atualizar(PedidoModel pedido, int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception($"Pedido do Id: {id} não foi encontrado.");
            }

            pedidoPorId.UsuarioId = pedido.UsuarioId;
            pedidoPorId.EnderecoEntrega = pedido.EnderecoEntrega;
            pedidoPorId.Status = pedido.Status;
            pedidoPorId.MetodoPagamento = pedido.MetodoPagamento;

            _dbContext.Pedidos.Update(pedidoPorId);
            await _dbContext.SaveChangesAsync();

            return pedidoPorId;
        }

        public async Task<PedidoModel> BuscarPorId(int id)
        {
            return await _dbContext.Pedidos.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoModel>> BuscarTodosPedidos()
        {
            return await _dbContext.Pedidos.ToListAsync();
        }
    }
}