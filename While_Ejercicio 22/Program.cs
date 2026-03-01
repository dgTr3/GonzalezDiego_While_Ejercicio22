Console.WriteLine("Pedir una contraseña hasta que sea correcta.");
string contraseña = "1234";
while( contraseña!="1234")
{
    Console.WriteLine("Ingrese contraseña");
    contraseña=Console.ReadLine();
}
Console.WriteLine();