using System.ComponentModel;

namespace NewtonAndRunge
{
    internal class Program
    {

        const int PointsCount = 4;
        const int Pdk = 9;

        static double[] Time = { 0, 1, 2, 3 };
        static double[] DirtElement = { 2, 8, 10, 8 };

        static double[][] BuildDifferenceTable()
        {
          double[][] DoubleDifference = new double[PointsCount][];

            for (int i = 0; i < PointsCount; i++)
            {
                DoubleDifference[i] = new double[PointsCount];
                DoubleDifference[i][0] = DirtElement[i];
            }

            for (int j = 1; j < PointsCount; j++)
            {
                for (int i = 0; i < PointsCount - j; i++)
                {
                    DoubleDifference[i][j] = (DoubleDifference[i + 1][j - 1] - DoubleDifference[i][j - 1]) /
                        (Time[i + j] - Time[i]);
                }
            }

            return DoubleDifference;
        }

        static double Newton(double x, double[][] DoubleDifference)
        {
            double Result = DoubleDifference[0][0];
            double Power = 1;

            for (int i = 1; i < PointsCount; i++)
            {
                Power = Power * (x - Time[i - 1]);
                Result = Result + DoubleDifference[0][i] * Power;
            }

            return Result;
        }

        static double SearchPdk(double t, double[][] DoubleDifference)
        {
            return Newton(t, DoubleDifference) - Pdk;
        }

        static double Bisect(double a, double b, double[][] DoubleDifference, out double Error)
        {
          for (int k = 1; k <= 3; k++)
          {
          double c = (a + b) / 2;

          if (SearchPdk(c, DoubleDifference) > 0)
          {
            b = c;
          }

          else
          {
             a = c;
          }

          }
            Error = (b - a) / 2;
            return (a + b) / 2;
        }

        static double Trapezoid(int Steps, double[][] DoubleDifference)
        {
            double h = 3.0 / Steps;
            double Sum = (Newton(0, DoubleDifference) + Newton(3, DoubleDifference)) / 2;

            for (int i = 1; i < Steps; i++)
            {
                Sum = Sum + Newton(i * h, DoubleDifference);
            }

            return Sum * h;
        }

        static double Runge(double Coarse, double Fine)
        {
            return Fine + (Fine - Coarse) / 3;
        }

        static void Main(string[] args)
        {
           
        }
    }
}
