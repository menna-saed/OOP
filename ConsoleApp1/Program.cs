using System.Text;

namespace ConsoleApp1;

internal class Program
{
    static void Main(string[] args)
    {
           
        StringBuilder sb = new StringBuilder();
        sb.Append("Ahmed");
        sb.Append(" Reda");
           
        string result = sb.ToString();
        Console.WriteLine(result.Length);
    }
}