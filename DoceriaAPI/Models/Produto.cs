using System.ComponentModel.DataAnnotations;

namespace DoceriaAPI.Models
{
    public class Produto
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [Required]
        public decimal Preco { get; set; }
        
        public string? Descricao { get; set; }
        
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        
        public bool Ativo { get; set; } = true;
        
        // Relacionamento com ItemVenda
        public ICollection<ItemVenda> ItensVenda { get; set; } = new List<ItemVenda>();
    }
}