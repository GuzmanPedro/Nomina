namespace Nomina
{
    public class EmpleadoPorHora : Empleado
    {
        public double HorasTrabajadas { get; set; }
        public decimal PagoPorHora { get; set; }

        public EmpleadoPorHora(string nombre, string apellido, double horas, decimal tarifa)
            : base(nombre, apellido)
        {
            HorasTrabajadas = horas;
            PagoPorHora = tarifa;
        }

        public override decimal CalcularPago()
        {
            if (HorasTrabajadas <= 40)
                return (decimal)HorasTrabajadas * PagoPorHora;
            else
            {
                double horasExtras = HorasTrabajadas - 40;
                return (40 * PagoPorHora) + (decimal)horasExtras * (PagoPorHora * 1.5m);
            }
        }
    }
}

