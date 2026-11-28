namespace CalculadoraRpn.API.Operators
{
    /// <summary>
    /// Contrato común de todos los operadores. El motor RPN solo conoce esta interfaz
    /// (polimorfismo): no sabe si el operador concreto es una Suma, una Division, etc.
    /// </summary>
    public interface IOperador
    {
        string Simbolo { get; }
        string Nombre { get; }
        decimal Calcular(decimal n1, decimal n2);
        string Descripcion();
    }
}
