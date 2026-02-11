using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodStack.Produtos.Api.Models.Entities;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Password { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Role { get; set; } = "USER";

    public bool Enabled { get; set; } = true;

    public bool AccountNonExpired { get; set; } = true;

    public bool AccountNonLocked { get; set; } = true;

    public bool CredentialsNonExpired { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
