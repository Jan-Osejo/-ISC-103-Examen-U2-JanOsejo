namespace CalculadoraRpn.API.Operators
{
    public class Suma : OperadorBase
    {
        public Suma() : base("+", "Suma") { }

        public override decimal Calcular(decimal n1, decimal n2)
        {
            return n1 + n2;
        }
    }
}
