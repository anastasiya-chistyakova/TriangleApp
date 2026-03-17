using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriangleApp
{
    public class Triangle
    {
        // Публичные поля
        public double a;
        public double b;
        public double c;

        // Конструктор с использованием this
        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Метод проверки существования треугольника
        public bool IsValid()
        {
            // Проверка условия: сумма любых двух сторон больше третьей
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        // Метод вывода значений сторон
        public void PrintSides()
        {
            Console.WriteLine($"Стороны треугольника: a={a}, b={b}, c={c}");
        }
    }
}