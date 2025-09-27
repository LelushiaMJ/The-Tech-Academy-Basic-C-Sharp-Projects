using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyReportAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //double num1 = 18.7451242;
            //float num2 = 16.3f;

            //float total = (float)num1 + num2;

            //Console.WriteLine(total);

            //Console.WriteLine("Academy of Learning Career College");
            //Console.WriteLine("Student Daily Report");

            //// Asks for name and saves response as string
            //Console.WriteLine("What is your name?");
            //string yourName = Console.ReadLine();

            //// Asks for course and saves response as string
            //Console.WriteLine("What course are you on?");
            //string courseName = Console.ReadLine();

            //// Asks for page number and saves as a byte by converting input
            //Console.WriteLine("What page number?");
            //byte pageNumber = Convert.ToByte(Console.ReadLine());

            //// Asks whether help is needed and converts response to boolean value
            //Console.WriteLine("Do you need help with anything? Please answer \"true\" or \"false\"");
            //bool needsHelp = Convert.ToBoolean(Console.ReadLine());

            //// Asks if any positive experiences occurred and saves as string
            //Console.WriteLine("Were there any positive epxeriences you'd like to share? Please give specifics.");
            //string positiveExperiences = Console.ReadLine();

            //// Asks if any feedback wants to be given and saves to string
            //Console.WriteLine("Is there any other feedback you'd like to provide? Please be specific.");
            //string feedback = Console.ReadLine();

            //// Asks how many hours were studied and saves as a byte by converting input
            //Console.WriteLine("How many hours did you study today?");
            //int hoursStudied = Convert.ToByte(Console.ReadLine());

            //Console.WriteLine("Thank you for your answers. An Instructor will respond shortly. Have a great day!");
            //Console.ReadLine();

            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");
            Console.WriteLine("Please enter the package weight:");
            // assign inputted weight as a variable with type float
            float weight = float.Parse(Console.ReadLine());

            // check if weight is over 50
            if (weight >= 50)
            {
                // if weight is over or equal to 50, end program early by returning
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day!");
                return;
            }
            else
            {
                // if weight is less than 50, proceed with logic
                Console.WriteLine("Please enter the package width:");
                // assign inputted width as a variable with type float
                float width = float.Parse(Console.ReadLine());

                Console.WriteLine("Please enter the package height:");
                // assign inputted height as a variable with type float
                float height = float.Parse(Console.ReadLine());

                Console.WriteLine("Please enter the package length:");
                // assign inputted length as a variable with type float
                float length = float.Parse(Console.ReadLine());

                // check if the weight, height, and length added together are more than or equal to 50
                if (width + height + length >= 50)
                {
                    // if true, exit program early
                    Console.WriteLine("Package too big to be shipped via Package Express.");
                    return;
                }
                else
                {
                    // if false, proceed with calculating the final shipping price by multiplying all inputs and dividing by 100 then assigning to float variable
                    float finalShippingPrice = ((height * width * length) * weight) / 100;
                    // output final shipping price concatenated to a string
                    Console.WriteLine("Your estimated total for shipping this package is: $" + finalShippingPrice);
                    Console.WriteLine("Thank you.");
                }
            }
        }
    }
}
