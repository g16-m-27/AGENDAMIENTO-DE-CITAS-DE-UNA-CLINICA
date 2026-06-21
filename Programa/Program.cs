using System;

class Paciente
{
    public string Cedula;
    public string Nombre;
    public int Edad;
    public string Sexo;
    public string Telefono;
    public string Especialidad;
    public string Medico;
    public string Fecha;
    public string Hora;
    public string Motivo;
    public string Estado;
}

class Program
{
    static Paciente[] pacientes = new Paciente[100];
    static int contador = 0;

    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== AGENDA DE TURNOS =====");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Mostrar pacientes");
            Console.WriteLine("3. Buscar paciente");
            Console.WriteLine("4. Salir");
            Console.Write("Opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Registrar();
                    break;

                case 2:
                    Mostrar();
                    break;

                case 3:
                    Buscar();
                    break;
            }

        } while (opcion != 4);
    }

    static void Registrar()
    {
        Paciente p = new Paciente();

        Console.Write("Cédula: ");
        p.Cedula = Console.ReadLine();

        Console.Write("Nombre: ");
        p.Nombre = Console.ReadLine();

        Console.Write("Edad: ");
        p.Edad = Convert.ToInt32(Console.ReadLine());

        Console.Write("Sexo: ");
        p.Sexo = Console.ReadLine();

        Console.Write("Teléfono: ");
        p.Telefono = Console.ReadLine();

        Console.Write("Especialidad: ");
        p.Especialidad = Console.ReadLine();

        Console.Write("Médico: ");
        p.Medico = Console.ReadLine();

        Console.Write("Fecha: ");
        p.Fecha = Console.ReadLine();

        Console.Write("Hora: ");
        p.Hora = Console.ReadLine();

        Console.Write("Motivo: ");
        p.Motivo = Console.ReadLine();

        p.Estado = "Programada";

        pacientes[contador] = p;
        contador++;

        Console.WriteLine("\nPaciente registrado.");
        Console.ReadKey();
    }

    static void Mostrar()
    {
        Console.Clear();

        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine("----------------------");
            Console.WriteLine("Cédula: " + pacientes[i].Cedula);
            Console.WriteLine("Nombre: " + pacientes[i].Nombre);
            Console.WriteLine("Edad: " + pacientes[i].Edad);
            Console.WriteLine("Especialidad: " + pacientes[i].Especialidad);
            Console.WriteLine("Fecha: " + pacientes[i].Fecha);
            Console.WriteLine("Hora: " + pacientes[i].Hora);
        }

        Console.ReadKey();
    }

    static void Buscar()
    {
        Console.Write("Ingrese la cédula: ");
        string cedula = Console.ReadLine();

        for (int i = 0; i < contador; i++)
        {
            if (pacientes[i].Cedula == cedula)
            {
                Console.WriteLine("Paciente encontrado:");
                Console.WriteLine("Nombre: " + pacientes[i].Nombre);
                Console.WriteLine("Fecha: " + pacientes[i].Fecha);
                Console.WriteLine("Hora: " + pacientes[i].Hora);
                Console.ReadKey();
                return;
            }
        }

        Console.WriteLine("Paciente no encontrado.");
        Console.ReadKey();
    }
}