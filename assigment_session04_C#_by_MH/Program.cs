using System.Net.Http.Headers;
using System.Numerics;
using System.Transactions;

namespace assigment_session04_C__by_MH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q_1
            //Console.WriteLine("enter number can be divided by 3 and 4  ");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else { Console.WriteLine("No");
            //}


            #endregion

            #region Q-2
            //Console.Write("enter number :  ");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number < 0)
            //{
            //    Console.WriteLine("Negative");

            //}
            //else {
            //    Console.WriteLine("Positive");
            //}


            #endregion

            #region Q-3
            //Console.Write("enter number1 :  ");
            //int.TryParse(Console.ReadLine(), out int number1);
            //Console.Write("enter number 2:  ");
            //int.TryParse(Console.ReadLine(), out int number2);
            //Console.Write("enter number3 :  ");
            //int.TryParse(Console.ReadLine(), out int number3);
            //int max=Math.Max(number1,Math.Max(number2,number3));
            //int min=Math.Min(number1,Math.Min(number2,number3));
            //Console.WriteLine($"Max:{max}\n Min:{min}");





            #endregion

            #region Q-4

            //Console.WriteLine("enter number check (odd,even) ");
            //int.TryParse(Console.ReadLine(), out int number);
            //if (number % 2 == 0 )
            //{
            //    Console.WriteLine("Even number");
            //}
            //else
            //{
            //    Console.WriteLine("Odd number");
            //}



            #endregion

            #region Q-5

            //Console.WriteLine("enter char to check ");
            //String? chr = Console.ReadLine();
            //if (chr.ToLower() == "a" || chr.ToLower() == "u" || chr.ToLower() == "e" || chr.ToLower() == "o" || chr.ToLower() == "i")
            //{ Console.WriteLine("Vowel"); }
            //else { Console.WriteLine("consonant"); }


            #endregion

            #region Q-6
            //Console.WriteLine("enter number to print  all numbers between 1 to that number ");
            //int.TryParse(Console.ReadLine(), out int number);
            //for (int i=number;i>=1;i--) {
            //    Console.WriteLine($"number :{i}"); }



            #endregion

            #region Q-7

            //Console.WriteLine("enter number  ");
            //int.TryParse(Console.ReadLine(), out int number);
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine(i*number);
            //}




            #endregion

            #region Q-8

            //Console.WriteLine("enter number ");
            //int.TryParse(Console.ReadLine(), out int number);

            //for (int i = number; i >= 1; i--)
            //{
            //    int result;
            //    if (i % 2 == 0)
            //    {
            //        result = i;
            //        Console.WriteLine($"even number ={result}");

            //    }



            //}


            #endregion

            #region Q-9
            //Console.WriteLine("enter two integers then prints the power");
            //double.TryParse(Console.ReadLine(), out double x);

            //double.TryParse(Console.ReadLine(), out double y);
            //double z = Math.Pow(x, y);
            //Console.WriteLine($"result={z}");




            #endregion

            #region Q-10

            //Console.WriteLine("enter subject 1");
            //double.TryParse (Console.ReadLine(), out double x1);
            //Console.WriteLine("enter subject 2");
            //double.TryParse(Console.ReadLine(), out double x2);
            //Console.WriteLine("enter subject 3");
            //double.TryParse(Console.ReadLine(), out double x3);
            //Console.WriteLine("enter subject 4");
            //double.TryParse(Console.ReadLine(), out double x4);
            //Console.WriteLine("enter subject 5");
            //double.TryParse(Console.ReadLine(), out double x5);
            //double z = (x1 + x2 + x3 + x4 + x5);
            //double y = z / 5;
            //double p = (z * 100) / 500;
            //Console.WriteLine($"Total Marks:{z}");
            //Console.WriteLine($"avarage Marks:{y}");
            //Console.WriteLine($"percentage Marks:{p}");



            #endregion

            #region Q-11
            //Console.WriteLine("enter month number ");
            //int.TryParse(Console.ReadLine(), out int month);
            //    switch(month){
            //    case 1 or 3 or 5 or 7 or 8 or 10 or 12:

            //        Console.WriteLine("Days in Month: 31");
            //        break;
            //    case 4 or 6 or 9 or 11:
            //        Console.WriteLine("Days in Month: 30");
            //        break;
            //    case 2:
            //        Console.WriteLine(" Days in Month: 28 or 29");
            //        break;
            //    default: Console.WriteLine("invaild");
            //        break;



            //}


            #endregion

            #region Q-12
            //Console.WriteLine("welcome to calultor \n choose option ");
            //Console.WriteLine("1: + ");
            //Console.WriteLine("2 : -");
            //Console.WriteLine("3:* ");
            //Console.WriteLine("4: /");
            //int.TryParse(Console.ReadLine(), out int result);
            //switch (result) {
            //    case 1: Console.WriteLine("enter 2 number ");
            //        int.TryParse(Console.ReadLine(), out int x);
            //        int.TryParse(Console.ReadLine(), out int y);
            //        Console.WriteLine($"result ={x+y}");
            //        break;
            //    case 2:
            //        Console.WriteLine("enter 2 number ");
            //        int.TryParse(Console.ReadLine(), out int z);
            //        int.TryParse(Console.ReadLine(), out int c);
            //        Console.WriteLine($"result ={z - c}");
            //        break;
            //    case 3:
            //        Console.WriteLine("enter 2 number ");
            //        int.TryParse(Console.ReadLine(), out int c1);
            //        int.TryParse(Console.ReadLine(), out int c2);
            //        Console.WriteLine($"result ={c1 * c2}");
            //        break;
            //    case 4:
            //        Console.WriteLine("enter 2 number ");
            //        int.TryParse(Console.ReadLine(), out int b1);
            //        int.TryParse(Console.ReadLine(), out int b2);
            //        Console.WriteLine($"result ={b1 * b2}");
            //        break;
            //        default : Console.WriteLine("error Number not found ");
            //        break;


            //}






            #endregion

            #region Q-13
            //Console.WriteLine("enter name => reverse");
            //string? name = Console.ReadLine();
            //Console.WriteLine(name.Reverse());

            //// بحاول فيها بيمثود مش عايز تطلع ناتج 



            #endregion

            #region Q-14

            //Console.WriteLine("enter int number ");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.WriteLine(num);
            ////  فيه مشكله عندي بالسوال ده 





            #endregion

            #region Q-15
            //Console.WriteLine("enter  prime number within range ");
            //int.TryParse(Console.ReadLine(), out int num);

            //for (int i = num; i > 1; i--)
            //{
            //    int result =i;

            //    if ((i/1) == 1 && (i/i)== 1  &&  (i%2)==0)
            //    {
            //        Console.WriteLine(i );



            //    }
            //    Console.WriteLine(result);
            //    // حاولت بس معادلة رقم اولي مش عايز تضبط


            //}

            #endregion




            #region Q-16

            //Console.WriteLine("enter number decimal");
            //int.TryParse(Console.ReadLine(), out int  x);
            //string binary ="";
            //if (x == 0) { Console.WriteLine("valuse binary =0000"); }
            //else if (x > 0) {
            //    while (x > 0)
            //    {
            //        int remo = x % 2;
            //        binary += remo;
            //        x /= 2;
            //    }
            //    Console.WriteLine(binary);
            //}
            //// حاولت اجرب في دابل الارصفار بتبقي كتير


            #endregion

            #region Q-17
            //  Console.WriteLine("enter x1");
            //  int.TryParse(Console.ReadLine(), out int x1);
            //  Console.WriteLine("enter y1");
            //  int.TryParse(Console.ReadLine(), out int y1);
            //  Console.WriteLine("enter x2");
            //  int.TryParse(Console.ReadLine(), out int x2);
            //  Console.WriteLine("enter y1");
            //  int.TryParse(Console.ReadLine(), out int y2);
            //  Console.WriteLine("enter x3");
            //  int.TryParse(Console.ReadLine(), out int x3);
            //  Console.WriteLine("enter y3");
            //  int.TryParse(Console.ReadLine(), out int y3);
            //int total = x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2);
            //  Console.WriteLine(Math.Abs(total));
            //  // جبت قانون من برا عشان مش مترجم



            #endregion


            #region Q-18
            //Console.WriteLine("enter time (per hours)");
            //double.TryParse(Console.ReadLine(), out double time);
            //switch (time) {
            //    case >= 2 and <= 3:
            //        Console.WriteLine("considered highly efficient.");
            //        break;
            //    case > 3 and <= 4:
            //        Console.WriteLine("instructed to increase their speed. ");
            //        break;
            //    case > 4 and <= 5:
            //        Console.WriteLine("provided with training to enhance their speed.");

            //        break;
            //    case > 5:
            //        Console.WriteLine("are required to leave the company. ");
            //        break;
            //    default:
            //        Console.WriteLine("erorr!!!!!!!");
            //        break;

            //}



            #endregion

            #region Q-19

            //Console.WriteLine("enter number (matrix n*n)");
            //int.TryParse(Console.ReadLine(), out int num);

            //for (int i = 0; i < num; i++) {
            //    for (int j = 0; j < num; j++) {
            //        if (j == i) { Console.Write("1"); }
            //        else { Console.Write("0"); }

            //    }

            //    Console.WriteLine();
            //}



            #endregion

            #region Q-20
            //int[] sumNum = { 1, 2, 3, 4, 5, 6, 7 };
            //Console.WriteLine(sumNum.Sum());




            #endregion

            #region Q-21

            //int[] sumNum = { 1, 2, 3, 4, 5, 6, 7 };
            //int[] sumNum2 = { 1, 2, 9, 7, 8, 6, 4 };
            //Array.Sort(sumNum);
            //Array.Sort(sumNum2);
            //foreach (int i in sumNum)
            //{
            //    Console.WriteLine(i);
            //}
            //foreach (int i in sumNum2)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion



            #region Q-22
            //int[] sumNum = { 1, 2, 3, 4, 5, 6, 7 ,28};
            //Console.WriteLine(sumNum.Count());


            #endregion




            #region Q-23


            //int[] sumNum = { 1, 2, 3, 4, 5, 6, 7 ,28,45,36,78,14};
            //Console.WriteLine($"max number element=> {sumNum.Max()}");
            //Console.WriteLine($"min number element=> {sumNum.Min()}");

            #endregion



            #region Q-24
            //int[] sumNum = { 1, 2, 3, 4, 5, 6, 7, 28, 45, 36, 78, 14 };
            //Console.WriteLine(sumNum.Max());
            //int result;
            //Console.WriteLine("");
            ////(session) لسه مخدتش تفاصيل فيها في 




            #endregion


            #region Q-25
            //int[] numbers = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            ////معنديش تفاصيل ليها 




            #endregion


            #region Q-26
            // String[] str = { "this is a test", "all your base", "word" };
            //Console.WriteLine( str.Reverse());
            // output مش مطلوب  



            #endregion


            #region Q-27

            //int[] numbers = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            //numbers .Reverse ();
            //Console.WriteLine(numbers.Reverse());
            ////نغس السوال 26

            #endregion



        }
    }
}
