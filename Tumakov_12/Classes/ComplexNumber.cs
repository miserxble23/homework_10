using System;
namespace ComplexNumber_Class
{
    class ComplexNumber
    {
        public double Real { get; set; } //действительная часть
        public double Imaginary { get; set; } //Imaginary - мнимая часть
        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }
        // Сложение комплексных чисел
        public ComplexNumber Add(ComplexNumber other)
        {
            return new ComplexNumber(this.Real + other.Real, this.Imaginary + other.Imaginary); //(a + bi) + (c + di) = (a + c) + (b + d)i
        }
        // Вычитание комплексных чисел
        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(this.Real - other.Real, this.Imaginary - other.Imaginary); //(a + bi) - (c + di) = (a - c) + (b - d)i
        }
        // Умножение комплексных чисел
        public ComplexNumber Multiply(ComplexNumber other)
        {
            double real = this.Real * other.Real - this.Imaginary * other.Imaginary;
            double imaginary = this.Real * other.Imaginary + this.Imaginary * other.Real;
            return new ComplexNumber(real, imaginary); //(a + bi) × (c + di) = (ac - bd) + (ad + bc)i
        }
        // Проверка на равенство
        public bool Equals(ComplexNumber other)
        {
            return this.Real == other.Real && this.Imaginary == other.Imaginary;
        }
        // Переопределение метода ToString()
        public override string ToString()
        {
            if (Imaginary >= 0)
                return $"{Real} + {Imaginary}i";
            else
                return $"{Real} - {Math.Abs(Imaginary)}i";
        }
    }
}