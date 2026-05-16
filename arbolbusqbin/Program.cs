using arbolbusqbin;

ArbolBB a = new ArbolBB();

a.Insertar(14);
a.Insertar(9);
a.Insertar(17);
a.Insertar(6);
a.Insertar(13);
a.Insertar(20);

Console.WriteLine("Recorrido InOrden:");
a.RecorrerInOrden();

Console.WriteLine("\n");

Console.Write("Buscar 9: "+a.Buscar(9));
Console.WriteLine();
Console.Write("Buscar 15: "+a.Buscar(15));

Console.ReadKey();
