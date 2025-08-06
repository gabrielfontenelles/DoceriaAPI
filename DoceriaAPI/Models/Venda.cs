using System.ComponentModel.DataAnnotations;

namespace DoceriaAPI.Models
{
    public class Venda
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string NomeCliente { get; set; } = string.Empty;
        
        [Phone]
        public string? TelefoneCliente { get; set; }
        
        public DateTime DataVenda { get; set; } = DateTime.Now;
        
        public decimal Total { get; set; }
        
        public string Status { get; set; } = "Pendente"; // Pendente, Concluída, Cancelada
        
        public string TipoVenda { get; set; } = "Presencial"; // Presencial, WhatsApp
        
        public string? Observacoes { get; set; }
        
        // Relacionamento
        public ICollection<ItemVenda> ItensVenda { get; set; } = new List<ItemVenda>();
    }
}