using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SistemaDeVendas.Model;

namespace SistemaDeVendas.Data.Map
{
    public class PedidoMap : IEntityTypeConfiguration<PedidoModel>
    {
        public void Configure(EntityTypeBuilder<PedidoModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UsuarioId);
            builder.Property(x => x.EnderecoEntrega).IsRequired().HasMaxLength(180);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.MetodoPagamento).IsRequired();
        }
    }
}