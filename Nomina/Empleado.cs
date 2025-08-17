namespace Nomina
{
    public abstract class Empleado
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        public Empleado(string nombre, string apellido)
        {
            Nombre = nombre;
            Apellido = apellido;
        }

        public abstract decimal CalcularPago();

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Empleado: {Nombre} {Apellido}");
            Console.WriteLine($"Pago semanal: {CalcularPago():C}");
        }
    }
}
