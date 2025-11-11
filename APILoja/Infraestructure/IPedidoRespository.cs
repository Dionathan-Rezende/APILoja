using APILoja.Domain;
using Loja.API.Domain;

public interface IPedidoRepository
{
    Task<Pedido> GetByIdAsync(int id);
    Task<IEnumerable<Pedido>> ListAsync();
    Task AddAsync(Pedido pedido);
    Task UpdateAsync(Pedido pedido); 
}


public interface IProdutoRepository
{
    Task<Produto> GetByIdAsync(int id);
}