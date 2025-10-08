using System;
using System.Diagnostics.Metrics;
namespace Övning3_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vi anställer bara studenter är du student j för Ja och n för Nej");
            string x=Console.ReadLine();
            switch (x)
            {
                case "j":
                    Console.WriteLine("Hur gammal är du");
                    int y = int.Parse(Console.ReadLine());
                    if (y <= 22)
                        Console.WriteLine("Vi vill gärna anställa dig");
                    else
                        Console.WriteLine("Vi letar tyvärr efter annan personal just nu");
                    break;
                default:
                    Console.WriteLine("Vi letar tyvärr efter annan personal just nu");
                break;
            }
        }
    }
}