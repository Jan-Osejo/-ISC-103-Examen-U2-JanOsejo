using System.Globalization;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services
{
    public class RpnService : IRpnService
    {
        // Búsqueda por símbolo: no hay switch/if por operador. Agregar un operador nuevo
        // solo requiere crear la clase y registrarla en Program.cs.
        private readonly Dictionary<string, IOperador> _operadores;
        private readonly List<IOperador> _lista;

        // Los operadores llegan por inyección de dependencias (todos los IOperador registrados).
        public RpnService(IEnumerable<IOperador> operadores)
        {
            _lista = operadores.ToList();
            _operadores = _lista.ToDictionary(o => o.Simbolo);
        }

        public ResultadoRpnDto Evaluar(string expresion)
        {
            var resultado = new ResultadoRpnDto();

            if (string.IsNullOrWhiteSpace(expresion))
            {
                return Invalida(resultado, "La expresión está vacía.");
            }

            // Split(null) separa por cualquier espacio en blanco (espacios, tabs...).
            string[] tokens = expresion.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            var pila = new Stack<decimal>(); // LIFO: último en entrar, primero en salir
            int orden = 0;

            try
            {
                foreach (string token in tokens)
                {
                    if (_operadores.TryGetValue(token, out IOperador? operador))
                    {
                        if (pila.Count < 2)
                        {
                            return Invalida(resultado,
                                $"Operandos insuficientes para el operador '{token}': se necesitan 2 valores y hay {pila.Count}.");
                        }

                        // El primero que sale es el operando DERECHO, el segundo el IZQUIERDO.
                        decimal derecho = pila.Pop();
                        decimal izquierdo = pila.Pop();
                        pila.Push(Normalizar(operador.Calcular(izquierdo, derecho)));
                    }
                    else if (decimal.TryParse(token,
                                 NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                 CultureInfo.InvariantCulture, out decimal numero))
                    {
                        pila.Push(Normalizar(numero));
                    }
                    else
                    {
                        return Invalida(resultado, $"Token desconocido: '{token}'.");
                    }

                    resultado.Pasos.Add(new PasoDto
                    {
                        Orden = ++orden,
                        Token = token,
                        Pila = FormatearPila(pila)
                    });
                }
            }
            catch (DivideByZeroException)
            {
                return Invalida(resultado, "División entre cero.");
            }
            catch (OverflowException)
            {
                return Invalida(resultado, "Desbordamiento numérico: el resultado es demasiado grande.");
            }
            catch (ArgumentException ex)
            {
                return Invalida(resultado, ex.Message);
            }

            if (pila.Count != 1)
            {
                return Invalida(resultado,
                    $"Valores sobrantes en la pila: quedaron {pila.Count} valores y se esperaba 1.");
            }

            resultado.EsValida = true;
            resultado.Resultado = pila.Peek();
            return resultado;
        }

        public List<OperadorDto> GetOperadores()
        {
            return _lista.Select(o => new OperadorDto
            {
                Simbolo = o.Simbolo,
                Nombre = o.Nombre,
                Descripcion = o.Descripcion()
            }).ToList();
        }

        private static ResultadoRpnDto Invalida(ResultadoRpnDto resultado, string error)
        {
            resultado.EsValida = false;
            resultado.Resultado = null;
            resultado.Error = error;
            return resultado;
        }

        // Muestra la pila de la base a la cima: "5 1 2" (Stack enumera de la cima a la base).
        private static string FormatearPila(Stack<decimal> pila)
        {
            decimal[] valores = pila.ToArray();
            Array.Reverse(valores);
            return string.Join(" ", valores.Select(v => v.ToString(CultureInfo.InvariantCulture)));
        }

        // Quita ceros sobrantes: 2.50 -> 2.5, 7.0 -> 7.
        private static decimal Normalizar(decimal valor)
        {
            return valor / 1.000000000000000000000000000000000m;
        }
    }
}
