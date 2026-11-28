using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    [Table("pasos")]
    public class PasoEntity : BaseEntity
    {
        [Column("orden")]
        public int Orden { get; set; }

        [Column("token")]
        public string Token { get; set; } = "";

        [Column("pila")]
        public string Pila { get; set; } = "";

        // Llave foránea + navegación "muchos" -> "uno"
        [Column("operacion_id")]
        public Guid OperacionId { get; set; }

        [ForeignKey(nameof(OperacionId))]
        public virtual OperacionEntity Operacion { get; set; } = null!;
    }
}
