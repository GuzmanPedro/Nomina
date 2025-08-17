namespace Nomina
{
    public class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; set; }

        public EmpleadoAsalariado(string nombre, string apellido, decimal salarioSemanal)
            : base(nombre, apellido)
        {
            SalarioSemanal = salarioSemanal;
        }

        public override decimal CalcularPago()
        {
            return SalarioSemanal;
        }
    }
}

