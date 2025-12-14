
string intro = "                         === Main Menu==================================" + "\n"
             + "                        |  P - Print numbers                            |" + "\n"
             + "                        |  A - Add a number                             |" + "\n"
             + "                        |  M - Display mean of the numbers              |" + "\n"
             + "                        |  S - Display the smallest number              |" + "\n"
             + "                        |  L - Display the largest number               |" + "\n"
             + "                        |  F - Find a number                            |" + "\n"
             + "                        |  C - Clear the whole list                     |" + "\n"
             + "                        |  Q - Quit                                     |" + "\n"
             + "                         ===============================================";
List<double> numbers = [];
double y = 0;
double m = 0;
while (true)
{
    Console.WriteLine(intro);
    char order = Convert.ToChar(Console.ReadLine());
    if (order == 'P' || order == 'p')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("[] - the list is empty");
        }
        else
        {
            Console.Write("[");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);
                if (i < numbers.Count - 1)
                {
                    Console.Write(" ");
                }
            }
            Console.Write("]");
        }
    }
    if (order == 'A' || order == 'a')
    {
        Console.Write("Enter the number to add: ");
        int AddedNumber = Convert.ToInt32(Console.ReadLine());
        numbers.Add(AddedNumber);
        Console.WriteLine(AddedNumber + " added");
    }
    if (order == 'M' || order == 'm')
    {

        for (int i = 0; i < numbers.Count; i++)
        {
            y = y + numbers[i];
        }
        m = y / numbers.Count;
        Console.WriteLine("Mean: " + m);
    }
    if (order == 'S' || order == 's')
    {
        double temp = numbers[0];
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] < temp)
            {
                temp = numbers[i];
            }
        }
        Console.WriteLine("the smallest number  is: " + temp);
    }
    if (order == 'L' || order == 'l')
    {
        double temp = numbers[0];
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > temp)
            {
                temp = numbers[i];
            }
        }
        Console.WriteLine("the largest number  is: " + temp);
    }
    if (order == 'F' || order == 'f')
    {
        Console.Write("Enter the number to search: ");
        double num = Convert.ToInt32(Console.ReadLine());
        Boolean isExist = false;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (num == numbers[i])
            {
                Console.WriteLine("Needed number in index " + i);
                isExist = true;
            }
        }
        if (!isExist)
        {
            Console.WriteLine("Needed number not in the list");
        }
    }
    if (order == 'C' || order == 'c')
    {
        numbers.RemoveAll(x => 1 == 1);
        Console.WriteLine("List clear succeed");
    }
    if (order == 'Q' || order == 'q')
    {
        break;
    }
}


