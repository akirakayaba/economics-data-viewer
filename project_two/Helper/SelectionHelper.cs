

namespace project_two.Helper
{
    public static class SelectionHelper
    {
        public static int starting_year = 2017, ending_year = 2021;
        public static char GetUserSelections()
        {
            Console.WriteLine();
            Console.WriteLine($"'Y' to adjust the range of years(currently {starting_year} to {ending_year})");
            Console.WriteLine("'R' to print a regional summary");
            Console.WriteLine("'M' to print a specific metric for all regions");
            Console.WriteLine("'X' to exit the program");
            Console.WriteLine();
            Console.Write("Your Selection : ");
            char input = Char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();
            Console.WriteLine();
            return input;
        }
        public static void getStartingYear() {
            while (true)
            {
                Console.Write($"Starting year (1970 to 2021) : ");
                string input = Console.ReadLine() ?? " ";
                if (int.TryParse(input, out int year))
                {
                    if (year >= 1970 && year <= 2021) { starting_year = year; break; }
                    else Console.WriteLine("Invalid Input : Input must be between 1970 and 2021"); continue;
                }
                else
                {
                    Console.WriteLine("Invalid Input : Please try again");
                    continue;
                }
            }
        }

        public static void getEndingYear() {
            Console.WriteLine();
            while (true) {
                Console.Write($"Ending year ({starting_year} to {starting_year + 4}) : ");
                string input = Console.ReadLine() ?? " ";
                if (int.TryParse(input, out int year)) { 
                    if (year >= starting_year && year <= 2021){
                        if (year >= starting_year && year <= (starting_year + 4)) { ending_year = year; break; }
                        else Console.WriteLine($"ERROR: Ending year must be an integer between {starting_year} and {starting_year + 4}.");
                    }
                    else Console.WriteLine("ERROR: Ending year must be an integer between {starting_year} and {starting_year + 4}.\""); continue;
                }
                else
                {
                    Console.WriteLine("Invalid Input : Please try again");
                    continue;
                }
            }
        }
    }

}
