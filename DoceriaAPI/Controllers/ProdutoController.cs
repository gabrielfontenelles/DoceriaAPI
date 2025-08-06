using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoceriaAPI.Data;
using DoceriaAPI.Models;

namespace DoceriaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {

        private readonly DoceriaDbContext _context;
        public ProdutosController(DoceriaDbContext context)
        {
            _context = context;
        }


        // GET: api/produtos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.Produtos.Where(p => p.Ativo).ToListAsync();
        }

        // GET: api/produtos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            return produto;
        }

        //POST: api/produtos
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            produto.DataCadastro = DateTime.Now;
            produto.Ativo = true;

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduto), new { id = produto.Id }, produto);
        }
    }
}