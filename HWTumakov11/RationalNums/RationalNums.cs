using System.Diagnostics.Metrics;

namespace HWTumakov.RationalNums
{
    internal class RationalNums
    {
        private static int EuclidAlgoritm(int num1, int num2)
        {
            while (num2 != 0)
            {
                (num1, num2) = (num2, num1 % num2);
            }
            return num1;
        }
        private void Reduce()
        {
            int nod = EuclidAlgoritm(Numerator, Denominator);
            if (nod > 1)
            {
                Numerator /= nod;
                Denominator /= nod;
            }
        }
        public int Numerator;
        public int Denominator;
        public RationalNums(int numerator, int denominator)
        {
            if (denominator != 0)
            {
                Numerator = numerator;
                Denominator = denominator;
                this.Reduce();
            }
            else
            {
                throw new Exception("деление на ноль");
            }
        }
        public static bool operator ==(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator == num2.Numerator && num1.Denominator == num2.Denominator;
        }
        public static bool operator !=(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator != num2.Numerator || num1.Denominator != num2.Denominator;
        }
        public static bool Equals(RationalNums num1, RationalNums num2)
        {
            return num1 == num2;
        }
        public static RationalNums operator -(RationalNums num1, RationalNums num2)
        {
            RationalNums ans;
            if (num1.Denominator == num2.Denominator)
            {
                ans = new RationalNums(num1.Numerator - num2.Numerator, num1.Denominator);
            }
            else
            {
                int nod = EuclidAlgoritm(num1.Denominator, num2.Denominator);
                int denominator = (num1.Denominator * num2.Denominator) / nod;
                int numerator = (num1.Numerator * (num2.Denominator / nod)) - (num2.Numerator * (num1.Denominator / nod));
                ans = new RationalNums(numerator, denominator);
            }
            return ans;
        }
        public static RationalNums operator +(RationalNums num1, RationalNums num2)
        {
            RationalNums ans;
            if (num1.Denominator == num2.Denominator)
            {
                ans = new RationalNums(num1.Numerator + num2.Numerator, num1.Denominator);
            }
            else
            {
                int nod = EuclidAlgoritm(num1.Denominator, num2.Denominator);
                int denominator = (num1.Denominator * num2.Denominator) / nod;
                int numerator = (num1.Numerator * (num2.Denominator / nod)) + (num2.Numerator * (num1.Denominator / nod));
                ans = new RationalNums(numerator, denominator);
            }
            return ans;
        }
        public static RationalNums operator ++(RationalNums num1)
        {
            num1.Numerator += num1.Denominator;
            return num1;
        }
        public static RationalNums operator --(RationalNums num1)
        {
            num1.Numerator -= num1.Denominator;
            return num1;
        }
        public static bool operator >(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator * num2.Denominator > num2.Numerator * num1.Denominator;
        }
        public static bool operator <(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator * num2.Denominator < num2.Numerator * num1.Denominator;
        }
        public static bool operator >=(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator * num2.Denominator >= num2.Numerator * num1.Denominator;
        }
        public static bool operator <=(RationalNums num1, RationalNums num2)
        {
            return num1.Numerator * num2.Denominator <= num2.Numerator * num1.Denominator;
        }
        public string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
        public static RationalNums operator *(RationalNums num1, RationalNums num2)
        {
            RationalNums ans = new RationalNums(num1.Numerator * num2.Numerator, num1.Denominator * num2.Denominator);
            return ans;
        }
        public static RationalNums operator /(RationalNums num1, RationalNums num2)
        {
            RationalNums ans = new RationalNums(num1.Numerator * num2.Denominator, num1.Denominator * num2.Numerator);
            return ans;
        }
        public static RationalNums operator %(RationalNums num1, RationalNums num2)
        {
            RationalNums ans = num1 / num2;
            ans.Numerator = (ans.Numerator / ans.Denominator > 0) ? ans.Numerator % ans.Denominator : ans.Numerator;
            return ans;
        }

        public static explicit operator int(RationalNums num)
        {
            return num.Numerator / num.Denominator;
        }

        public static explicit operator float(RationalNums num)
        {
            return (float)num.Numerator / num.Denominator;
        }

        public static implicit operator RationalNums(int num)
        {
            return new RationalNums(num, 1);
        }
        public static implicit operator RationalNums(float num)
        {
            int counter = 1;
            while ((int)Math.Abs(num) < Math.Abs(num))
            {
                num *= 10;
                counter *= 10;
            }
            return new RationalNums((int)num, counter);
        }

    }
}
