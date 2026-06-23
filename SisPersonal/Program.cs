// See https://aka.ms/new-console-template for more information
using EspacioEmpleado;

Empleado[] empleados = new Empleado[3];

empleados[0] = new Empleado("Juan", "Loco", new DateTime(1996, 04, 25), 'C', 800000 , Cargos.Auxiliar);
empleados[1] = new Empleado("Jorge", "Pussi", new DateTime(1980, 05, 21), 'C', 2000000, Cargos.Investigador);
empleados[2] = new Empleado("Luis", "Leinard", new DateTime(2001, 12, 15), 'S', 2200000 , Cargos.Ingeniero);

empleados[1].FechaIngreso = new DateTime(2010, 01, 01);

double montoTotalSueldos = 0;

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Antiguedad del empleado {i}: {empleados[i].Antiguedad()}");
    montoTotalSueldos += empleados[i].Salario();
}

int clave = 0;
int faltaJubilacion = 65;

for(int i = 0; i < 3; i++)
{
    if(faltaJubilacion > empleados[i].FaltaJubilacion())
    {
        faltaJubilacion = empleados[i].FaltaJubilacion();
        clave = i;
    }
}



Console.WriteLine($"El monto Total de los Sueldos a pagar {montoTotalSueldos}");

Console.WriteLine($"Nombre: {empleados[clave].Nombre}, {empleados[clave].Apellido}. Edad: {empleados[clave].Edad()}. Antiguedad: {empleados[clave].Antiguedad()}. Años para jubilarse: {empleados[clave].FaltaJubilacion()}");
