namespace CalculadoraRpn.API.Operators
{
    public class Multiplicacion : OperadorBase
    {
        public Multiplicacion() : base("*", "Multiplicacion") { }

        public override decimal Calcular(decimal n1, decimal n2)
        {
            return n1 * n2;
        }
    }
}
