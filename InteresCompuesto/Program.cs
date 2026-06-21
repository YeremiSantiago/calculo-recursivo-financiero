public class Program
{
    /// <summary>
    /// Calcula el monto total de una inversión aplicando interés compuesto
    /// de forma recursiva durante un número determinado de años.
    /// </summary>
    /// <param name="i">
    /// Tasa de interés anual expresada en valor decimal.
    /// Por ejemplo: 10% = 0.10
    /// </param>
    /// <param name="m">
    /// Monto inicial de la inversión.
    /// </param>
    /// <param name="n">
    /// Número de años de la inversión.
    /// Debe ser un valor mayor o igual a cero.
    /// </param>
    /// <returns>
    /// El monto total de la inversión luego de aplicar el interés compuesto.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Se lanza cuando el número de años es negativo.
    /// </exception>
    public static decimal CalcularMontoTotal(decimal i, decimal m, int n)
    {
        if (n == 0)
        {
            return m;
        }
        else if (n > 0)
        {
            return CalcularMontoTotal(i, m, n - 1) * (1 + i);
        }
        else
        {
            throw new InvalidOperationException("No se puede hacer la operacion con un numero negativo");
        }
    }
    /// <summary>
    /// Punto de entrada del programa.
    /// Solicita al usuario el tiempo de la inversión y muestra
    /// el monto total calculado.
    /// </summary>
    /// <param name="args">
    /// Argumentos de línea de comandos 
    /// </param>
    public static void Main(string[] args)
    {
        const decimal m = 100000;
        const decimal x = 10m;
        const decimal i = x / 100;

        Console.WriteLine("Ingresa el tiempo de la inversion en años:");

        if (!int.TryParse(Console.ReadLine(), out int n))
        {
            Console.WriteLine("El valor ingresado no es valido.");
            return;
        }

        try
        {
            Console.WriteLine($"El resultado es : {CalcularMontoTotal(i, m, n):F2}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ha ocurrido un error: {ex.Message}");
        }
    }
}
