using Loja.API.Domain;
using Loja.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class PedidosController : ControllerBase
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProdutoRepository _produtoRepository;

    public PedidosController(IPedidoRepository pedidoRepository, IProdutoRepository produtoRepository)
    {
        _pedidoRepository = pedidoRepository;
        _produtoRepository = produtoRepository;
    }
    [HttpPost]
    public async Task<IActionResult> IniciarPedido()
    {
        var pedido = new Pedido(); 
        await _pedidoRepository.AddAsync(pedido);
        return CreatedAtAction(nameof(ObterPedido), new { id = pedido.Id }, pedido);
    }

    [HttpPost("{id}/itens")]
    public async Task<IActionResult> AdicionarItem(int id, [FromBody] AdicionarItemDto dto)
    {
        try
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null) return NotFound("Pedido não encontrado.");

            var produto = await _produtoRepository.GetByIdAsync(dto.ProdutoId);
            if (produto == null) return NotFound("Produto não encontrado.");

            pedido.AdicionarItem(produto, dto.Quantidade);

            await _pedidoRepository.UpdateAsync(pedido);
            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/itens/{produtoId}")]
    public async Task<IActionResult> RemoverItem(int id, int produtoId)
    {
        try
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null) return NotFound("Pedido não encontrado.");

            pedido.RemoverItem(produtoId);

            await _pedidoRepository.UpdateAsync(pedido);
            return Ok(pedido); 
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/fechar")]
    public async Task<IActionResult> FecharPedido(int id)
    {
        try
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null) return NotFound("Pedido não encontrado.");

            pedido.FecharPedido();

            await _pedidoRepository.UpdateAsync(pedido);
            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListarPedidos()
    {
        var pedidos = await _pedidoRepository.ListAsync();
        return Ok(pedidos);
    }

   
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPedido(int id)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido == null)
        {
            return NotFound();
        }
        return Ok(pedido);
    }
}