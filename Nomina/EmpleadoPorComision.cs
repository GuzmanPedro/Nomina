namespace Nomina
{
    public class EmpleadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoPorComision(string nombre, string apellido, decimal ventas, decimal tarifa)
            : base(nombre, apellido)
        {
            VentasBrutas = ventas;
            TarifaComision = tarifa;
        }

        public override decimal CalcularPago()
        {
            return VentasBrutas * TarifaComision;
        }
    }
}
