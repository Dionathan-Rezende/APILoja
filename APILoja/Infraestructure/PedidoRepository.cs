using APILoja.Domain;
using Loja.API.Domain;
using Microsoft.EntityFrameworkCore;

namespace Loja.API.Infrastructure
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly PedidoContext _context;

        public PedidoRepository(PedidoContext context)
        {
            _context = context;
        }

        public async Task<Pedido> GetByIdAsync(int id)
        {

            return await _context.Pedidos
                                 .Include(p => p.Itens)
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pedido>> ListAsync()
        {
            return await _context.Pedidos.AsNoTracking().ToListAsync();
        }

        public async Task AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            await _context.SaveChangesAsync();
        }
    }

    public class ProdutoRepository : IProdutoRepository
    {
        private readonly PedidoContext _context;
        public ProdutoRepository(PedidoContext context) { _context = context; }

        public async Task<Produto> GetByIdAsync(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }
    }
}