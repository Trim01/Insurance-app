using Prometheus;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using System.Transactions;

namespace Insurance_app
{
    public class Program
    {
        //global variables
        public static decimal TotalDeviceCost = 0m;
        public static string CheckName = "";
        public static string singledeviceoutput = "";
        public static decimal DeviceCost = 0m;
        public static string DeviceName = "";       
        public static int DeviceCount = 0;
        public static int DeviceCategoryUser = 0;
        public static List<string> DEVICECATEGORY = new List<string> { "Laptop", "Desktop", "Other" };

        static void Main(string[] args)

        {
            // Display
            Console.WriteLine("----------Innsurance App----------");

            //Repeat Device Data
            char continueinput = 'y';
            while (continueinput == 'y' || continueinput.Equals('y'))
            {                
                Console.WriteLine(SingleDevice());
                Console.WriteLine(Summary());

                Console.WriteLine("\n\nDo you want to enter another device? (y/n)");
                continueinput = Console.ReadLine().ToLower()[0];
            }         
            Console.WriteLine(FinalSummary());
        }
        public static string Summary()
        {
            string summary = "";
            
            summary += $"Device Name: {DeviceName}";
            summary += $"\nDevice cost: ${DeviceCost}";
            summary += $"\nAmount of devices: {DeviceCount}";
            summary += $"\nDevice catgeory: {DEVICECATEGORY[DeviceCategoryUser - 1]}\n-----------------------";   

            return summary;
        }
        public static object SingleDevice()
        {
            //declare Local variabels
            List<string> Questions = new List<string> { "\n-----------------\nEnter Device Name\n-----------------", "\n-----------\nDevice Cost\n-----------", "\n--------\nEnter Amount\n--------", "\n-----------\nDevice Type\n----------\n1 Laptop  \n2 Desktop \n3 Other\n----------" };
            decimal overallcost,Depreiciation;
            Console.WriteLine(Questions[0]);
            DeviceName = Console.ReadLine();
            Console.WriteLine(Questions[1]);
            DeviceCost = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine(Questions[2]);
            DeviceCount = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Questions[3]);
            DeviceCategoryUser = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("-----------------");

            //Calculate Device Cost
            TotalDeviceCost = DeviceCost * DeviceCount;

            //Insurance
            if(DeviceCount > 5)
            {
                overallcost = DeviceCount - 5 * TotalDeviceCost * 0.9m;
            }

            //SUMMARY TEXT
            Depreiciation = DeviceCost;

            //6 Months Insurance
            for (int MonthCounter =1; MonthCounter <=6; MonthCounter++)
            {
                Depreiciation = Depreiciation * 0.95m;
                Console.WriteLine($"Month { MonthCounter}: {Depreiciation:C}");

            }
            return "-----Device Logged-----";
        }
        public static string FinalSummary()
        {
                return "---------Final Summary---------";
        }
        static string CheckDevice(string question)

        {
            while (true)
            {
                Console.Write(question);

                string nameInput = Console.ReadLine(); 

                if (Regex.IsMatch(nameInput,@"^[A-Za-z2-3]+$"))
                {
                    nameInput = nameInput[0].ToString().ToUpper() + nameInput.Substring(1);

                    return nameInput;

                }
                  else 
                {
                    Console.WriteLine("Error!: Name cannot contain special characters");

                }

            }
        }
        
    }
}






