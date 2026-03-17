using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TriangleApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Создаем валидный треугольник (3, 4, 5)
            Triangle validTriangle = new Triangle(3, 4, 5);

            // Создаем невалидный треугольник (1, 2, 4)
            Triangle invalidTriangle = new Triangle(1, 2, 4);

            // Выводим информацию в консоль
            Console.WriteLine("=== Информация о треугольниках ===");

            Console.WriteLine("\nТреугольник 1:");
            validTriangle.PrintSides();
            Console.WriteLine($"Треугольник валидный: {validTriangle.IsValid()}");

            Console.WriteLine("\nТреугольник 2:");
            invalidTriangle.PrintSides();
            Console.WriteLine($"Треугольник валидный: {invalidTriangle.IsValid()}");

            // Выводим информацию в форму
            DisplayTriangleInfo(validTriangle, "Треугольник 1");
            DisplayTriangleInfo(invalidTriangle, "Треугольник 2");
        }

        private void DisplayTriangleInfo(Triangle triangle, string title)
        {
            string info = $"{title}:\r\n";
            info += $"Стороны: a={triangle.a}, b={triangle.b}, c={triangle.c}\r\n";
            info += $"Существует: {(triangle.IsValid() ? "Да" : "Нет")}\r\n\r\n";

            // Добавляем в текстовое поле на форме
            textBoxInfo.AppendText(info);
        }
    }
}