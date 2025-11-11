namespace APILoja.Domain
{
    public class ItemPedido
    {
        public int id { get; private set; }
        public int ProdutoId { get; private set; }
        public string NomeProduto { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }

        internal ItemPedido(int ProdutoId, string NomeProduto, int Quantidade, decimal PrecoUnitario)
        {
            this.ProdutoId = ProdutoId;
            this.NomeProduto = NomeProduto;
            this.Quantidade = Quantidade;
            this.PrecoUnitario = PrecoUnitario;
        }
    }
}
