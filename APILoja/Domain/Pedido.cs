using APILoja.Domain;
using System.Diagnostics.Eventing.Reader;

namespace Loja.API.Domain
{
    public class Pedido
    {
        public int Id { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public PedidoStatus Status { get; private set; }
        private readonly List<ItemPedido> _itens = new List<ItemPedido>();

        public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

        public Pedido()
        {
            DataCriacao = DateTime.Now;
            Status = PedidoStatus.Aberto;
        }

        public void AdicionarItem(Produto produto, int quantidade)
        {

            if (Status == PedidoStatus.Fechado)
            {
                throw new Exception("Não é possível adicionar itens a um pedido fechado.");
            }

            var itemExistente = _itens.FirstOrDefault(i => i.ProdutoId == produto.Id);

            if (itemExistente != null)
            {

            }
            else
            {
                _itens.Add(new ItemPedido(produto.Id, produto.Nome, quantidade, produto.Preco));
            }
        }

        public void RemoverItem(int produtoId)
        {
            if (Status == PedidoStatus.Fechado)
            {
                throw new Exception("Não é possível remover itens de um pedido fechado.");
            }

            var item = _itens.FirstOrDefault(i => i.ProdutoId == produtoId);
            if (item != null)
            {
                _itens.Remove(item);
            }
        }

        public void FecharPedido()
        {
            if (!_itens.Any())
            {
                throw new Exception("Um pedido só pode ser fechado se contiver pelo menos um produto.");
            }

            if (Status == PedidoStatus.Aberto)
            {
                Status = PedidoStatus.Fechado;
            }
        }
    }
}
