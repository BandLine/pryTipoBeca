namespace pryTipoBeca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            double promedio;
            string tipoBeca;

            Console.WriteLine("Ingresa el nombre del alumno: ");
            nombre = Console.ReadLine();
            Console.WriteLine("Ingresa el promedio del alumno: ");
            promedio = double.Parse(Console.ReadLine());

            if (promedio < 7)
            {
                tipoBeca = "No te alcanza beca.";
            }
            else if (promedio < 8)
            {
                tipoBeca = "Beca de servicio.";
            }
            else if (promedio < 9)
            {
                tipoBeca = "Beca de alimentación.";
            }
            else
            {
                tipoBeca = "Beca de excelencia";
            }

            Console.WriteLine("Alumno: " + nombre);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Beca: " + tipoBeca);
        }
    }
}
