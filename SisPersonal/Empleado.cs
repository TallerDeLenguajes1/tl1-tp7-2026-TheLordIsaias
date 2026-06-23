namespace EspacioEmpleado
{
    public enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }
    public class Empleado
    {
        private string nombre;
        public string Nombre
        {
            get => nombre;
        }
        private string apellido;
        public string Apellido
        {
            get => apellido;
        }
        private DateTime fecNacimiento;
        public DateTime FechaNacimiento
        {
            get => fecNacimiento;
        }
        private char estadoCivil;
        public char EstadoCivil
        {
            get => estadoCivil;
        }
        private DateTime fecIngreso;
        public DateTime FechaIngreso
        {
            get => fecIngreso;
            set => fecIngreso = value;
        }
        private double sueldoBase;
        public double SueldoBase
        {
            get => sueldoBase;
        }

        private Cargos cargo;
        public Cargos Cargo
        {
            get => cargo;
        }
        public Empleado(string nombre, string apellido, DateTime fecNacimiento, char estadoCivil, double sueldoBase, Cargos cargo)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.fecNacimiento = fecNacimiento;
            this.estadoCivil = estadoCivil;
            this.fecIngreso = DateTime.Today;
            this.sueldoBase = sueldoBase;
            this.cargo = cargo;
        }

        public int Antiguedad()
        {
            return DateTime.Today.Year - FechaIngreso.Year;
        }
        public int Edad()
        {
            return DateTime.Today.Year - FechaNacimiento.Year;
        }
        public int FaltaJubilacion()
        {
            return 65 - Edad();
        }
        public double Salario()
        {
            int antiguedad = Antiguedad();
            double adicional = 0;
            if(antiguedad < 20)
            {
                adicional += SueldoBase * (antiguedad/100.0);
            }
            else
            {
                adicional += SueldoBase * 0.25;
            }
            if (Cargo == Cargos.Especialista || Cargo == Cargos.Ingeniero)
            {
                adicional += adicional * 0.5;
            }
            if(EstadoCivil == 'C')
            {
                adicional += 150000;
            }
            return SueldoBase + adicional;
        }
    }
}