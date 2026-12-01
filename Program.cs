using System;

namespace PointCounterFraction
{
    class Point
    {
        private int x;
        private int y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public Point()
        {
            x = 0;
            y = 0;
        }

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public void ShowData()
        {
            Console.WriteLine($"({x}, {y})");
        }
    }

    class Counter
    {
        private int min;
        private int max;
        private int currentData;

        public Counter(int min, int max)
        {
            this.min = min;
            this.max = max;
            currentData = min;
        }

        public void Increment()
        {
            if (currentData < max)
                currentData++;

            if (currentData >= max)
                currentData = min;
        }

        public int GetCurrent()
        {
            return currentData;
        }
    }

    class Fraction
    {
        public decimal Suret { get; }
        public decimal Mexrec { get; }

        public Fraction()
        {
            Suret = 1;
            Mexrec = 1;
        }

        public Fraction(decimal suret, decimal mexrec)
        {
            Suret = suret;
            Mexrec = mexrec;
        }

        public static Fraction operator +(Fraction first, Fraction second)
        {
            decimal suret = first.Suret * second.Mexrec + second.Suret * first.Mexrec;
            decimal mexrec = first.Mexrec * second.Mexrec;
            return new Fraction(suret, mexrec);
        }

        public static Fraction operator -(Fraction first, Fraction second)
        {
            decimal suret = first.Suret * second.Mexrec - second.Suret * first.Mexrec;
            decimal mexrec = first.Mexrec * second.Mexrec;
            return new Fraction(suret, mexrec);
        }

        public static Fraction operator *(Fraction first, Fraction second)
        {
            return new Fraction(first.Suret * second.Suret, first.Mexrec * second.Mexrec);
        }

        public static Fraction operator /(Fraction first, Fraction second)
        {
            return new Fraction(first.Suret * second.Mexrec, first.Mexrec * second.Suret);
        }

        public override string ToString()
        {
            return $"{Suret}/{Mexrec}";
        }
    }

    class Program
    {
        static void Main()
        {
            Point firstPoint = new Point();
            Point secondPoint = new Point(3, 5);
            firstPoint.ShowData();
            secondPoint.ShowData();

            Counter counter = new Counter(0, 100);
            counter.Increment();
            Console.WriteLine(counter.GetCurrent());
            counter.Increment();
            Console.WriteLine(counter.GetCurrent());

            Console.Write("Birinci surət: ");
            bool firstSuretOk = int.TryParse(Console.ReadLine(), out int firstSuret);
            Console.Write("Birinci məxrəc: ");
            bool firstMexrecOk = int.TryParse(Console.ReadLine(), out int firstMexrec);
            Console.Write("İkinci surət: ");
            bool secondSuretOk = int.TryParse(Console.ReadLine(), out int secondSuret);
            Console.Write("İkinci məxrəc: ");
            bool secondMexrecOk = int.TryParse(Console.ReadLine(), out int secondMexrec);

            if (!firstSuretOk || !firstMexrecOk || !secondSuretOk || !secondMexrecOk)
            {
                Console.WriteLine("Surət və məxrəc tam ədəd olmalıdır.");
                return;
            }

            if (firstMexrec == 0 || secondMexrec == 0)
            {
                Console.WriteLine("Məxrəc sıfır ola bilməz.");
                return;
            }

            Fraction first = new Fraction(firstSuret, firstMexrec);
            Fraction second = new Fraction(secondSuret, secondMexrec);
            Console.WriteLine($"{first} + {second} = {first + second}");
            Console.WriteLine($"{first} - {second} = {first - second}");
            Console.WriteLine($"{first} * {second} = {first * second}");

            if (second.Suret == 0)
                Console.WriteLine("Sıfıra bölmək olmur.");
            else
                Console.WriteLine($"{first} / {second} = {first / second}");
        }
    }
}
