namespace CalculadoraRpn.API.Operators
{
    public class Division : OperadorBase
    {
        public Division() : base("/", "Division") { }

        public override decimal Calcular(decimal n1, decimal n2)
        {
            if (n2 == 0)
            {
                throw new DivideByZeroException("División entre cero.");
            }
            return n1 / n2;
        }

        // Sobrescribe la descripción predeterminada para indicar la restricción.
        public override string Descripcion()
        {
            return "Division: el divisor no puede ser cero";
        }
    }
}
