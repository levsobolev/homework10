namespace fortumakov.complexNumbers
{
    public class ComplexNumbers
    {
        public float RealPart {  get; }
        public float ImaginaryPart { get; }

        public ComplexNumbers(float realPart, float imaginaryPart)
        {
            RealPart = realPart;
            ImaginaryPart = imaginaryPart;
        }

        public static ComplexNumbers operator +(ComplexNumbers number1, ComplexNumbers number2)
        {
            float realPart = number1.RealPart + number2.RealPart;
            float imaginaryPart = number1.ImaginaryPart + number2.ImaginaryPart;

            return new ComplexNumbers(realPart, imaginaryPart);
        }

        public static ComplexNumbers operator -(ComplexNumbers number1, ComplexNumbers number2)
        {
            float realPart = number1.RealPart - number2.RealPart;
            float imaginaryPart = number1.ImaginaryPart - number2.ImaginaryPart;

            return new ComplexNumbers(realPart, imaginaryPart);
        }

        public static ComplexNumbers operator *(ComplexNumbers number1, ComplexNumbers number2)
        {
            float realPart = number1.RealPart * number2.RealPart - number1.ImaginaryPart * number2.ImaginaryPart;
            float imaginaryPart = number1.RealPart * number2.ImaginaryPart + number1.ImaginaryPart * number2.RealPart;

            return new ComplexNumbers(realPart, imaginaryPart);
        }

        public override string ToString()
        {
            return $"{RealPart} + i{ImaginaryPart}";
        }

        public static bool operator ==(ComplexNumbers number1, ComplexNumbers number2)
        {
            return number1.ImaginaryPart == number2.ImaginaryPart && number1.RealPart == number2.RealPart;
        }

        public static bool operator !=(ComplexNumbers number1, ComplexNumbers number2)
        {
            return !(number1 == number2);
        }

        public override bool Equals(object? obj)
        {
            return obj is ComplexNumbers number && number == this;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RealPart, ImaginaryPart);
        }
    }
}
