using System;
namespace Rational_Class
{
    public class Rational
    {
        public int Numerator {  get; set; } 
        public int Denominator { get; set; }
        public Rational(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }
        public override bool Equals(object obj)
        {
            if (obj is Rational other)
            {
                return this.Numerator * other.Denominator == other.Numerator * this.Denominator;
            }
            return false;
        }
        public override int GetHashCode()
        {
            return (Numerator, Denominator).GetHashCode();
        }
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
        public static bool operator ==(Rational a, Rational b)
        {
            if (a is null && b is null) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }
        public static bool operator <(Rational a, Rational b)
        {
            return a.Numerator * b.Denominator < b.Numerator * a.Denominator;
        }
        public static bool operator >(Rational a, Rational b)
        {
            return a.Numerator * b.Denominator > b.Numerator * a.Denominator;
        }
        public static bool operator <=(Rational a, Rational b)
        {
            return a < b || a == b;
        }
        public static bool operator >=(Rational a, Rational b)
        {
            return a > b || a == b;
        }
        public static Rational operator +(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator + b.Numerator * a.Denominator,a.Denominator * b.Denominator); //a / b + c / d = (a×d + c×b)/ (b×d)
        }
        public static Rational operator -(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
        }
        public static Rational operator ++(Rational r)
        {
            return r + new Rational(1, 1);
        }
        public static Rational operator --(Rational r)
        {
            return r - new Rational(1, 1);
        }
        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational( a.Numerator * b.Numerator, a.Denominator * b.Denominator ); //(a/b) × (c/d) = (a×c)/(b×d)
        }

        public static Rational operator /(Rational a, Rational b)
        {
            return new Rational(a.Numerator * b.Denominator, a.Denominator * b.Numerator ); //(a/b) ÷ (c/d) = (a×d)/(b×c)
        }
        public static Rational operator %(Rational a, Rational b)
        {
            Rational quotient = a / b;
            int wholePart = (int)(float)quotient;
            return a - (b * new Rational(wholePart, 1)); //Возвращает остаток: a - b × целая часть
        }

        public static explicit operator float(Rational r)
        {
            return (float)r.Numerator / r.Denominator;
        }
        public static explicit operator int(Rational r)
        {
            return r.Numerator / r.Denominator;
        }

        public static implicit operator Rational(int n)
        {
            return new Rational(n, 1);
        }
    }
}
