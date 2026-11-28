namespace CalculadoraRpn.API.Operators
{
    /// <summary>
    /// Clase abstracta: guarda el símbolo y el nombre, obliga a las derivadas a implementar
    /// <see cref="Calcular"/> y ofrece una descripción predeterminada que pueden sobrescribir.
    /// </summary>
    public abstract class OperadorBase : IOperador
    {
        public string Simbolo { get; }
        public string Nombre { get; }

        protected OperadorBase(string simbolo, string nombre)
        {
            Simbolo = simbolo;
            Nombre = nombre;
        }

        public abstract decimal Calcular(decimal n1, decimal n2);

        public virtual string Descripcion()
        {
            return $"{Nombre}: {Simbolo}";
        }
    }
}
