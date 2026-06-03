using System.Text;
using System.Text.Json;

HttpClient client = new HttpClient();

client.BaseAddress = new Uri("http://localhost:5292/");

bool salir = false;

while (!salir)
{
    Console.WriteLine("\n--- VETERINARIA ---");
    Console.WriteLine("1. Crear Dueño");
    Console.WriteLine("2. Consultar Medicamentos");
    Console.WriteLine("3. Crear Animal");
    Console.WriteLine("4. Eliminar Animal");
    Console.WriteLine("5. Salir");

    Console.Write("Opción: ");
    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            await CrearDueno();
            break;

        case "2":
            await ConsultarMedicamentos();
            break;

        case "3":
            await CrearAnimal();
            break;

        case "4":
            await EliminarAnimal();
            break;

        case "5":
            salir = true;
            break;

        default:
            Console.WriteLine("Opción inválida");
            break;
    }
}

async Task CrearDueno()
{
    try
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Apellido: ");
        string apellido = Console.ReadLine()!;

        Console.Write("Telefono: ");
        string telefono = Console.ReadLine()!;

        var dueno = new
        {
            nombre,
            apellido,
            telefono
        };

        var json = JsonSerializer.Serialize(dueno);

        var contenido = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync("/duenos", contenido);

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Dueño creado correctamente");
        }
        else
        {
            Console.WriteLine("Error:");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

async Task ConsultarMedicamentos()
{
    try
    {
        var response = await client.GetAsync("/medicamentos");

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadAsStringAsync();

            Console.WriteLine("\nMedicamentos:");
            Console.WriteLine(data);
        }
        else
        {
            Console.WriteLine("Error:");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

async Task CrearAnimal()
{
    try
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        Console.Write("Edad: ");
        int edad;

        while (!int.TryParse(Console.ReadLine(), out edad))
        {
            Console.Write("Ingrese un número válido: ");
        }

        Console.Write("Id Tipo Animal: ");
        int idTipoAnimal;

        while (!int.TryParse(Console.ReadLine(), out idTipoAnimal))
        {
            Console.Write("Ingrese un número válido: ");
        }

        Console.Write("Id Dueño: ");
        int idDueno;

        while (!int.TryParse(Console.ReadLine(), out idDueno))
        {
            Console.Write("Ingrese un número válido: ");
        }

        Console.Write("Id Raza: ");
        int idRaza;

        while (!int.TryParse(Console.ReadLine(), out idRaza))
        {
            Console.Write("Ingrese un número válido: ");
        }

        var animal = new
        {
            nombre,
            edad,
            idTipoAnimal,
            idDueno,
            idRaza
        };

        var json = JsonSerializer.Serialize(animal);

        var contenido = new StringContent(
            json,
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync("/animales", contenido);

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Animal creado correctamente");
        }
        else
        {
            Console.WriteLine("Error:");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}
async Task EliminarAnimal()
{
    try
    {
        Console.Write("ID Animal: ");

        int id;

        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.Write("Ingrese un número válido: ");
        }

        var response = await client.DeleteAsync($"/animales/{id}");

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Animal eliminado correctamente");
        }
        else
        {
            Console.WriteLine("Error:");
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}