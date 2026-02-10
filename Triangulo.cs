using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exemplospoo
{
    public class Triangulo
    {
        public double xA { get; set; }
        public double xB { get; set; }
        public double xC { get; set; }

        public double CalcularArea()
        {
            double xP = (xA + xB + xC) / 2;
            return Math.Sqrt(xP * (xP - xA) * (xP - xB) * (xP - xC));
        }


        public double yA { get; set; }
        public double yB { get; set; }
        public double yC { get; set; }

        public double CalcularArea1()
        {
            double yP = (yA + yB + yC) / 2;
            return Math.Sqrt(yP * (yP - yA) * (yP - yB) * (yP - yC));
        }

        public double VerificarMaiorArea()
        {
            double areaX = CalcularArea();
            double areaY = CalcularArea1();

            if (areaX > areaY)
            {
                Console.WriteLine($"O triângulo X tem a maior área: {areaX:F2}²");
                return areaX;
            }
            else if (areaY > areaX)
            {
                Console.WriteLine($"O triângulo Y tem a maior área: {areaY:F2}²");
                return areaY;
            }
            else
            {
                Console.WriteLine($"Os triângulos X e Y têm áreas iguais: {areaX:F2}²");
                return areaX;
            }
        }
    }
}