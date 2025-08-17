namespace Nomina
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>()
            {
                new EmpleadoAsalariado("Juan", "Pérez", 5000m),
                new EmpleadoPorHora("Ana", "García", 45, 200m),
                new EmpleadoPorComision("Luis", "Torres", 30000m, 0.05m),
                new EmpleadoAsalariadoConComision("Marta", "López", 4000m, 20000m, 0.04m)
            };

            Console.WriteLine("=== Nómina Semanal ===\n");
            foreach (var empleado in empleados)
            {
                empleado.MostrarInformacion();
                Console.WriteLine("----------------------");
            }
        }
    }
}
