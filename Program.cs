/* leer 25 edades y realizar lo siguiente
1. ingresar edades
2 mostrar edades
3 mostrar mayores de edad
4 mostrar menores de edad*/

int[] edades=new int[25];

//1 ingresar edades

Console.WriteLine("Bienvenido, por favor introduzca las siguientes 25 edades: ");

for(int i=0;i<edades.Length;i++)
{
    try
    {
        Console.WriteLine($"introduzca la edad {i+1}: ");
        edades[i]=int.Parse(Console.ReadLine()!);
    }
    catch (FormatException)
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("Formato incorrecto ingrese su edad en el formato correspondiente.");
        i--;
        Console.ResetColor();
    }
}

//2 mostrar edades


//3 mostrar mayores de edad


//4 mostrar menores de edad