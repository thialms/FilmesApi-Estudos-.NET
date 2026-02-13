using System.ComponentModel.DataAnnotations;

namespace FilmesApi.Models;

public class Cinema
{
    [Key]
    [Required]
    public int Id { get; set; }
    [Required(ErrorMessage = "O campo de nome é obrigatório")]
    public string Nome { get; set; }
    public int EnderecoId { get; set; }
    //Explicita para o Entity que é uma relação 1:1
    //Gera uma instância do objeto
    public virtual Endereco Endereco { get; set; } // virtual - usado para poder utilizar o lazy
}
