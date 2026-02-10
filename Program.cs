using exemplospoo;

Triangulo triangulo = new Triangulo();
Console.WriteLine("Digite os lados do triângulo X:");
Console.WriteLine("Lado A:");
triangulo.xA = double.Parse(Console.ReadLine());
Console.WriteLine("Lado B:");
triangulo.xB = double.Parse(Console.ReadLine());
Console.WriteLine("Lado C:");
triangulo.xC = double.Parse(Console.ReadLine());


Console.WriteLine("Digite os lados do triângulo Y:");   
Console.WriteLine("Lado A:");
triangulo.yA = double.Parse(Console.ReadLine());
Console.WriteLine("Lado B:");
triangulo.yB = double.Parse(Console.ReadLine());
Console.WriteLine("Lado C:");
triangulo.yC = double.Parse(Console.ReadLine());

triangulo.VerificarMaiorArea();
