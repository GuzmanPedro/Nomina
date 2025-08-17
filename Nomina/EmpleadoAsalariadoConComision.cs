namespace Nomina
{
    public class EmpleadoAsalariadoConComision : Empleado
    {
        public decimal SalarioBase { get; set; }
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoAsalariadoConComision(string nombre, string apellido, decimal salarioBase, decimal ventas, decimal tarifa)
            : base(nombre, apellido)
        {
            SalarioBase = salarioBase;
            VentasBrutas = ventas;
            TarifaComision = tarifa;
        }

        public override decimal CalcularPago()
        {
            decimal comision = VentasBrutas * TarifaComision;
            decimal bonificacion = SalarioBase * 0.10m;
            return SalarioBase + comision + bonificacion;
        }
    }
}
