using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos
{
    /// <summary>DTO de entrada para POST /evaluar.</summary>
    public class EvaluarDto
    {
        [Display(Name = "expresión")]
        [Required(ErrorMessage = "La {0} es obligatoria")]
        [MaxLength(200, ErrorMessage = "La {0} no puede tener más de {1} caracteres")]
        public string Expresion { get; set; } = "";
    }
}
