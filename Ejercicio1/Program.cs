int edad;
string entrada;

do
{
    Console.Write("Ingrese una edad  (1 a 110): ");
    entrada = Console.ReadLine();

    if (!int.TryParse(entrada, out edad))
    {
        Console.WriteLine("Inválido. Ingrese una número válido.");
    }
    else if (edad < 1 || edad > 110)
    {
        Console.WriteLine("La edad debe ser entre 1 a 110.");
    }
} while (edad < 1 || edad > 110);

Console.WriteLine("Edad ingresada correctamente.");
