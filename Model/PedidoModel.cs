namespace SistemaDeVendas.Model
{
    public class PedidoModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string EnderecoEntrega { get; set; }
        public string Status { get; set; }
        public string MetodoPagamento { get; set; }
    }
}