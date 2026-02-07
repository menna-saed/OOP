

namespace Ass4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            //  This code is inefficient because string in C# is immutable.
            //  Every time the += operator is used, a new string object is created in memory.
            //String ProductList = " ";
            //for (int i = 1; i <= 50; i++)
            //{
            //    ProductList += "prod - " + i + ",";

            //}

            //StringBuilder ProductList = new StringBuilder();

            //for (int i = 1; i <= 50; i++)
            //{
            //    ProductList.Append(i);

            //}
            //String result = ProductList.ToString();
            //Console.WriteLine(result);

            //Q2

            //Console.WriteLine("Enter age:");
            //int age = int.Parse(Console.ReadLine());

            //Console.Write("Enter day of week");
            //int day = int.Parse(Console.ReadLine());


            //Console.Write("Do you have a student ID?  ");
            //string hasId = Console.ReadLine().ToLower();


            //double price = 0;
            //bool free = false;

            //if (age < 5 )
            //{
            //    price = 0;
            //    free = true;
            //}
            //else if (age >5 && age <12 )
            //{
            //    price = 30;
            //}
            //else if (age >= 13 && age <= 59)
            //{
            //    price = 50;
            //}
            //else
            //{
            //    price = 25;
            //}

            //bool isWeekend = (day == 6 || day == 7);
            //if (isWeekend)
            //{
            //    price += 10;
            //    Console.WriteLine("Weekend surcharge: +10 LE");
            //}

            //if (hasId == "yes")
            //{
            //    double discount = price * 0.2;
            //    price -= discount;
            //    Console.WriteLine($"Student discount (20%): -{discount} LE");
            //}
            //Console.WriteLine($"Final Price: {price} LE");


            //// Q3
            //string fileExtension = ".pdf";
            //string fileType;

            //switch(fileExtension)
            //    {
            //    case ".pdf":
            //        fileType = "PDF Document";
            //        break;


            //    case ".docx":
            //    case ".doc":
            //        fileType = "Word Document";
            //        break;

            //    case ".xlsx":
            //    case ".xls":
            //        fileType = "Excel Spreadsheet";
            //        break;

            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileType = "Image File";
            //        break;
            //    default:
            //        fileType = "Unknown File Type";
            //        break;
            //}
            //string filetype = fileExtension switch
            //{
            //    ".pdf" => "PDF Document",
            //    ".docx" or ".doc" => "Word Document",
            //    ".xlsx" or ".xls" => " Excel Spreadsheet",
            //    ".jpg" or ".png" or ".gif" => "Image File",
            //    _ => "Unknown File Type"
            //};

            //Q4 ---less readable when multiple conditions are chained together.
            //int temperature = 35;

            //string weatherAdvice = temperature < 0 ? "Freezing! Stay indoors." : temperature < 15 ? "Cold. Wear a jacket." :
            //                        temperature < 25 ? "Pleasant weather." : temperature < 35 ? "Warm. Stay hydrated." : 
            //                        "Hot! Avoid sun exposure.";
            //Console.WriteLine(weatherAdvice);

            //Q5
            // int attempts = 0;
            //bool isValid = false;

            //do
            //{
            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();
            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;

            //    foreach (char c in password)
            //    {

            //        if (char.IsUpper(c))
            //            hasUpper = true;

            //        else if (char.IsDigit(c))
            //            hasDigit = true;

            //        else if (char.IsWhiteSpace(c))
            //            hasSpace = true;

            //    }

            //    if (password.Length < 8)
            //        Console.WriteLine("- Password must be at least 8 characters long");
            //    if (!hasUpper)
            //        Console.WriteLine("- Password must contain at least one uppercase letter");
            //    if (!hasDigit)
            //        Console.WriteLine("- Password must contain at least one digit");

            //    if (hasSpace)
            //        Console.WriteLine("- Password must not contain spaces");

            //    isValid = password.Length >= 8 && hasUpper && hasDigit && !hasSpace;

            //    if (isValid)
            //    {
            //        Console.WriteLine("Password accepted!");
            //        break;
            //    }
            //} while (attempts < 5);
            //{

            //    if (!isValid)
            //    {
            //        Console.WriteLine("Password unaccepted!");

            //    }

            //}
            //Console.WriteLine(isValid);


            //Q7

            int[] Scores = { 85, 42, 98, 67, 55, 78, 39, 88, 72, 65, 60, 48 ,95};
            int sum = 0;
            int count = 0;
            int gradeA = 0, gradeB = 0, gradeC = 0, gradeD = 0, gradeF = 0;
            Console.WriteLine(Scores.Length);
            foreach (int i in Scores)
            {
                if (i < 50)
                {
                    Console.WriteLine("Failing score: " + i);
                }   

                if (i > 90)
                {
                    Console.WriteLine("First score above 90: " + i);
                    break;
                 } 
            }

            foreach (int i in Scores)
            {
                if (i >= 40)
                {
                    sum += i;
                    count++;
                }
              
            }
            double average = (count > 0) ? (double)sum / count : 0;
            Console.WriteLine("average " + average);


            foreach (int i in Scores)
            {
                if (i >= 90) gradeA++;
                else if (i >= 80) gradeB++;
                else if (i >= 70) gradeC++;
                else if (i >= 60) gradeD++;
                else gradeF++;

             
            }

            Console.WriteLine("gradeA " + gradeA);
            Console.WriteLine("gradeB " + gradeB);
            Console.WriteLine("gradeC " + gradeC);
            Console.WriteLine("gradeD " + gradeD);

            Console.WriteLine('H');
            
        }
       
            
    }
}