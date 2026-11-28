namespace CalculadoraRpn.API.Operators
{
    public class Resta : OperadorBase
    {
        public Resta() : base("-", "Resta") { }

        // n1 es el operando izquierdo y n2 el derecho: "10 4 -" => 10 - 4 = 6
        public override decimal Calcular(decimal n1, decimal n2)
        {
            return n1 - n2;
        }
    }
}
