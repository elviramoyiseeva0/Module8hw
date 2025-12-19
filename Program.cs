//namespace Module8hw
//{
//    internal class Program
//    {
//        delegate bool Check(int value);

//        static int[] GetValues(int[] arr, Check check)
//        {
//            int count = 0;

//            for (int i = 0; i < arr.Length; i++)
//            {
//                if (check(arr[i]))
//                {
//                    count++;
//                }
//            }

//            int[] result = new int[count];
//            int index = 0;

//            for (int i = 0; i < arr.Length; i++)
//            {
//                if (check(arr[i]))
//                {
//                    result[index] = arr[i];
//                    index++;
//                }
//            }

//            return result;
//        }

//        static bool IsEven(int value)
//        {
//            return value % 2 == 0;
//        }

//        static bool IsOdd(int value)
//        {
//            return value % 2 != 0;
//        }

//        static bool IsPrime(int value)
//        {
//            if (value < 2)
//            {
//                return false;
//            }

//            for (int i = 2; i < value; i++)
//            {
//                if (value % i == 0)
//                {
//                    return false;
//                }
//            }

//            return true;
//        }

//        static bool IsFibonacci(int value)
//        {
//            if (value == 0 || value == 1)
//            {
//                return true;
//            }

//            int num1 = 0;
//            int num2 = 1;
//            int num3 = 1;

//            while (num3 < value)
//            {
//                num3 = num1 + num2;
//                num1 = num2;
//                num2 = num3;
//            }

//            if (num3 == value)
//            {
//                return true;
//            }

//            return false;
//        }

//        static void Print(string text, int[] arr)
//        {
//            Console.Write(text);

//            for (int i = 0; i < arr.Length; i++)
//            {
//                Console.Write(arr[i] + " ");
//            }

//            Console.WriteLine();
//        }

//        static void Main(string[] args)
//        {
//            int[] arr = new int[] { 5, 6, 4, 87, 45, 100, 2, 7, 97, 86, 15, 11};

//            Print("arrray: ", arr);

//            int[] even = GetValues(arr, IsEven);
//            Print("even nums: ", even);

//            int[] odd = GetValues(arr, IsOdd);
//            Print("odd nums:", odd);

//            int[] prime = GetValues(arr, IsPrime);
//            Print("prime nums: ", prime);

//            int[] fibonacci = GetValues(arr, IsFibonacci);
//            Print("fibonacci nums: ", fibonacci);
//        }
//    }
//}

namespace Module8hw
{
    internal class Program
    {
        delegate void ActionDelegate();
        delegate bool PredicateDelegate(double value);
        delegate double CalcDelegate(double side1, double side2);

        static void Main(string[] args)
        {
            ActionDelegate showTime = ShowTime;
            ActionDelegate showDate = ShowDate;
            ActionDelegate showDay = ShowDay;

            showTime();
            showDate();
            showDay();

            Console.WriteLine();

            PredicateDelegate isPositive = IsPositive;

            double value1 = 5;
            double value2 = 4;

            if (isPositive(value1) && isPositive(value2))
            {
                Console.WriteLine("values " + value1 + ", " + value2 + " are positive");
            }

            Console.WriteLine();

            CalcDelegate triangleArea = TriangleArea;
            CalcDelegate rectangleArea = RectangleArea;

            double triangle = triangleArea(3, 4);
            Console.WriteLine("triangle area: " + triangle);

            double rectangle = rectangleArea(5, 6);
            Console.WriteLine("rectangle area: " + rectangle);
        }

        static void ShowTime()
        {
            Console.WriteLine("time: " + DateTime.Now.ToLongTimeString());
        }

        static void ShowDate()
        {
            Console.WriteLine("date: " + DateTime.Now.ToShortDateString());
        }

        static void ShowDay()
        {
            Console.WriteLine("day of week: " + DateTime.Now.DayOfWeek);
        }

        static bool IsPositive(double value)
        {
            if (value > 0)
            {
                return true;
            }

            return false;
        }

        static double TriangleArea(double side1, double height)
        {
            double triangleArea = (side1 * height) / 2;
            return triangleArea;
        }

        static double RectangleArea(double side1, double side2)
        {
            double rectangleArea = side1 * side2;
            return rectangleArea;
        }
    }
}
