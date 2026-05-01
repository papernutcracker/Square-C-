internal class Program
{
    static void Main(string[] args)
    {
        Square();  
    }

    static void Square()
    {
        int side;

        while (true)
        {
            Console.Write("Enter a positive side length: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out side) && side > 0)
            {
                break;
            }

            Console.WriteLine("Invalid input. Side must be a number greater than 0.");
        }

        Console.Write("Enter the character to draw with: ");
        char symbol = Console.ReadKey().KeyChar;
        Console.WriteLine("\n");

        for (int i = 0; i < side; i++)
        {
            for (int j = 0; j < side; j++)
            {
                Console.Write(symbol + " ");
            }
            Console.WriteLine();
        }
    }}
