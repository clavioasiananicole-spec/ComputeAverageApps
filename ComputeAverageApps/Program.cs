namespace ComputeAverageApps
{
    class ComputeAverageProgram
    {
        static void Main(string[] args)
        {
            double grade1, grade2, grade3, grade4, grade5;
            double average;


            Console.WriteLine("Enter 5 grades seperated by new lines: ");
            grade1 = Convert.ToDouble(Console.ReadLine());
            grade2 = Convert.ToDouble(Console.ReadLine());
            grade3 = Convert.ToDouble(Console.ReadLine());
            grade4 = Convert.ToDouble(Console.ReadLine());
            grade5 = Convert.ToDouble(Console.ReadLine());

            average = (grade1 + grade2 + grade3 + grade4 + grade5) / 5;

            double roundedAverage = Math.Round(average);
            Console.WriteLine("The Average is " + average + " and the round off is " + roundedAverage);

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}