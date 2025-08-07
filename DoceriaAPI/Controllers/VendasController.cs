using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoceriaAPI.Data;
using DoceriaAPI.Models;

namespace DoceriaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendasController : ControllerBase
    {
        private readonly DoceriaDbContext _context;

        public VendasController(DoceriaDbContext context)
        {
            _context = context;
        }

        // GET: api/vendas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venda>>> GetVendas()
        {
            return await _context.Vendas
                .Include(v => v.ItensVenda)
                    .ThenInclude(iv => iv.Produto)
                .OrderByDescending(v => v.DataVenda)
                .ToListAsync();
        }

        // GET: api/vendas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Venda>> GetVenda(int id)
        {
            var venda = await _context.Vendas
                .Include(v => v.ItensVenda)
                    .ThenInclude(iv => iv.Produto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venda == null)
            {
                return NotFound();
            }

            return venda;
        }

        // POST: api/vendas
        [HttpPost]
        public async Task<ActionResult<Venda>> PostVenda(Venda venda)
        {
            // Validar se todos os produtos existem
            foreach (var item in venda.ItensVenda)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                {
                    return BadRequest($"Produto com ID {item.ProdutoId} não encontrado.");
                }

                // Definir preço unitário e subtotal
                item.PrecoUnitario = produto.Preco;
                item.Subtotal = item.PrecoUnitario * item.Quantidade;
            }

            // Calcular total da venda
            venda.Total = venda.ItensVenda.Sum(item => item.Subtotal);
            venda.DataVenda = DateTime.Now;

            _context.Vendas.Add(venda);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVenda), new { id = venda.Id }, venda);
        }

        // PUT: api/vendas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVenda(int id, Venda venda)
        {
            if (id != venda.Id)
            {
                return BadRequest();
            }

            // Buscar venda existente
            var vendaExistente = await _context.Vendas
                .Include(v => v.ItensVenda)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vendaExistente == null)
            {
                return NotFound();
            }

            // Atualizar dados básicos da venda
            vendaExistente.NomeCliente = venda.NomeCliente;
            vendaExistente.TelefoneCliente = venda.TelefoneCliente;
            vendaExistente.Status = venda.Status;
            vendaExistente.TipoVenda = venda.TipoVenda;
            vendaExistente.Observacoes = venda.Observacoes;

            // Remover itens existentes
            _context.ItensVenda.RemoveRange(vendaExistente.ItensVenda);

            // Adicionar novos itens
            foreach (var item in venda.ItensVenda)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoId);
                if (produto == null)
                {
                    return BadRequest($"Produto com ID {item.ProdutoId} não encontrado.");
                }

                item.PrecoUnitario = produto.Preco;
                item.Subtotal = item.PrecoUnitario * item.Quantidade;
                item.VendaId = id;
            }

            vendaExistente.ItensVenda = venda.ItensVenda;
            vendaExistente.Total = vendaExistente.ItensVenda.Sum(item => item.Subtotal);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VendaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/vendas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenda(int id)
        {
            var venda = await _context.Vendas.FindAsync(id);
            if (venda == null)
            {
                return NotFound();
            }

            _context.Vendas.Remove(venda);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/vendas/relatorio/mensal
        [HttpGet("relatorio/mensal")]
        public async Task<ActionResult<object>> GetRelatorioMensal()
        {
            var hoje = DateTime.Today;
            var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
            var fimMes = inicioMes.AddMonths(1).AddDays(-1);

            var vendas = await _context.Vendas
                .Include(v => v.ItensVenda)
                    .ThenInclude(iv => iv.Produto)
                .Where(v => v.DataVenda >= inicioMes && v.DataVenda <= fimMes)
                .ToListAsync();

            var totalVendas = vendas.Sum(v => v.Total);
            var numeroPedidos = vendas.Count;
            var ticketMedio = numeroPedidos > 0 ? totalVendas / numeroPedidos : 0;

            // Produto mais vendido
            var produtosVendidos = vendas
                .SelectMany(v => v.ItensVenda)
                .GroupBy(iv => iv.Produto)
                .Select(g => new
                {
                    Produto = g.Key.Nome,
                    Quantidade = g.Sum(iv => iv.Quantidade),
                    Receita = g.Sum(iv => iv.Subtotal)
                })
                .OrderByDescending(p => p.Quantidade)
                .FirstOrDefault();

            return new
            {
                TotalVendas = totalVendas,
                NumeroPedidos = numeroPedidos,
                TicketMedio = ticketMedio,
                ProdutoMaisVendido = produtosVendidos?.Produto ?? "Nenhum"
            };
        }

        private bool VendaExists(int id)
        {
            return _context.Vendas.Any(e => e.Id == id);
        }
    }
}