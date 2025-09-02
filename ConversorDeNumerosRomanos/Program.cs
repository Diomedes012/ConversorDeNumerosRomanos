namespace ConversorDeNumerosRomanos
{
    internal class Program
    {
        public static readonly Dictionary<char, int> MapaRomanos = new Dictionary<char, int>()
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero romano  que desea convertir: ");
            string numRomano = Console.ReadLine().ToUpper();

            int resultado = 0;

            int valorAnterior = 0;

            for(int i = numRomano.Length - 1; i >= 0; i--)
            {
                char caracter = numRomano[i];

                if(!MapaRomanos.ContainsKey(caracter))
                {
                    Console.WriteLine("El numero romano ingresado no es valido.");
                    return;
                }

                int valorActual = MapaRomanos[caracter];

                if(valorActual < valorAnterior)
                {
                    resultado -= valorActual;
                }
                else
                {
                    resultado += valorActual;
                }

                valorAnterior = valorActual;
            }

            Console.WriteLine($"El numero romano {numRomano} es igual a {resultado}");

        }
    }
}
