namespace HWTumakov.ComplexNums
{
    internal class ComplexNums
    {
        public decimal Real;
        public decimal Imaginary;
        public ComplexNums(decimal real, decimal imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }
        public static ComplexNums operator +(ComplexNums a, ComplexNums b)
        {
            return new ComplexNums(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }
        public static ComplexNums operator -(ComplexNums a, ComplexNums b)
        {
            return new ComplexNums(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }
        public static ComplexNums operator *(ComplexNums a, ComplexNums b)
        {
            return new ComplexNums(a.Real * b.Real - a.Imaginary * b.Imaginary, a.Real * b.Imaginary + a.Imaginary * b.Real);
        }
        public static bool operator ==(ComplexNums a, ComplexNums b)
        {
            return a.Real == b.Real && a.Imaginary == b.Imaginary;
        }
        public static bool operator !=(ComplexNums a, ComplexNums b)
        {
            return a.Real != b.Real || a.Imaginary != b.Imaginary;
        }
        public override string ToString()
        {
            return $"{Real} {(Imaginary >= 0 ? '+' : '-')} {Math.Abs(Imaginary)}i";
        }
    }
}
