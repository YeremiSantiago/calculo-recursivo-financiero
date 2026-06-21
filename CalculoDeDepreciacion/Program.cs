
public class Program
{
    /// <summary>
    /// Calcula el valor residual (valor contable) de un activo fijo aplicando el método
    /// de depreciación por saldo decreciente, de forma recursiva.
    /// Implementa la fórmula: V(t) = V(t-1) * r, con caso base V(0) = V.
    /// </summary>
    /// <param name="V">Valor de compra original del activo (costo inicial).</param>
    /// <param name="r">Factor de retención de valor, calculado como (1 - d/100).</param>
    /// <param name="t">Años transcurridos desde la compra. Debe ser un valor no negativo.</param>
    /// <returns>El valor contable del activo al final del año <paramref name="t"/>.</returns>
    /// <exception cref="InvalidOperationException">
    /// Se lanza si <paramref name="t"/> es negativo o inválido.
    /// </exception>
    public static decimal CalcularValorResidual(decimal V, decimal r, int t)
    {
        
            if (t == 0)
            {
                return V;
            }
            else if (t > 0)
            {
                return CalcularValorResidual(V, r, t - 1) * r;
            }
            else
            {
                throw new InvalidOperationException("Los años no pueden ser negativos o invalidos");
            }
    }

    public static void Main(string[] args)
    {
        const decimal V = 1000;      // Valor de compra original (costo inicial)
        const decimal d = 20m;     // Tasa de depreciación anual (%)
        decimal r = 1m - (d / 100);  // Factor de retención de valor: 1 - (d / 100)
        
        
         Console.Write("Ingrese los años transcurridos (t): ");
         string entrada = Console.ReadLine()!;

        if (!int.TryParse(entrada, out int t))
        {
            Console.WriteLine("Ingresa un numero valido por favor");
            return;
        }

        try
        {
            // Se calcula el valor residual recursivamente y se redondea
            // a 2 decimales, ya que representa un valor monetario.
            decimal resultado = Math.Round(CalcularValorResidual(V, r, t), 2);

            Console.WriteLine($"Resultado: {resultado:F2}");
        }
        catch (InvalidOperationException ex)
        {
            // Se captura la excepción de años inválidos para mostrar
            // un mensaje claro en vez de que el programa se detenga abruptamente.
            Console.WriteLine($"Ha ocurrido un error : {ex.Message}");
        }
    }
}
