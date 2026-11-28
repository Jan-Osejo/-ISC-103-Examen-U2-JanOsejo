namespace CalculadoraRpn.API.Operators
{
    /// <summary>
    /// base ^ exponente usando solo decimal (Math.Pow trabaja con double, así que no se usa).
    /// Decisión de diseño: solo se aceptan exponentes ENTEROS (positivos, negativos o cero).
    /// Un exponente fraccionario (2 0.5 ^) se rechaza con un mensaje claro.
    /// </summary>
    public class Potencia : OperadorBase
    {
        public Potencia() : base("^", "Potencia") { }

        public override decimal Calcular(decimal n1, decimal n2)
        {
            if (n2 != decimal.Truncate(n2))
            {
                throw new ArgumentException("Potencia: solo se admiten exponentes enteros.");
            }

            // Exponenciación por cuadrados: pocas multiplicaciones incluso con exponentes grandes.
            // (long) lanza OverflowException si el exponente es absurdamente grande.
            long exponente = (long)Math.Abs(n2);
            decimal resultado = 1m;
            decimal baseActual = n1;

            while (exponente > 0)
            {
                if ((exponente & 1) == 1)
                {
                    resultado *= baseActual;
                }
                exponente >>= 1;
                if (exponente > 0)
                {
                    baseActual *= baseActual;
                }
            }

            if (n2 < 0)
            {
                if (resultado == 0)
                {
                    throw new DivideByZeroException("División entre cero.");
                }
                return 1m / resultado;
            }
            return resultado;
        }

        public override string Descripcion()
        {
            return "Potencia: base ^ exponente (el exponente debe ser entero)";
        }
    }
}
