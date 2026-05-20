/* leer 25 edades y realizar lo siguiente
1. ingresar edades
2 mostrar edades
3 mostrar mayores de edad
4 mostrar menores de edad*/
int [] edades = new int [25];
//1 ingresar edades


//2 mostrar edades


//3 mostrar mayores de edad


//4 mostrar menores de edad
for(int i = 0 ; i < edades.Length ; i++)
{
    if(edades[i]<=18)
    {
        Console.Write($"{edades[i]}, ");
    }
}