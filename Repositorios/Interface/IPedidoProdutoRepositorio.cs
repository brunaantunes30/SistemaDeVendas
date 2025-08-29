using SistemaDeVendas.Model;

namespace SistemaDeVendas.Repositorios.Interface
{
    public interface IPedidoProdutoRepositorio
    {
        Task<List<PedidoProdutoModel>> BuscarTodosPedidosProdutos();
        Task<PedidoProdutoModel> BuscarPorId(int id);
        Task<PedidoProdutoModel> Adicionar(PedidoProdutoModel pedidoproduto);
        Task<PedidoProdutoModel> Atualizar(PedidoProdutoModel pedidoproduto, int id);
        Task<bool> Apagar(int id);
    }
}
