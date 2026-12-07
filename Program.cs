namespace _20261207_IfElseDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region --===   if-else  ===--

            int a = 10;
            //int b = -20;
            int b = 20;

            //Console.WriteLine($"({a}, {b})");

            //Console.Write("Enter a value for x: ");
            //string s = Console.ReadLine();
            //int x;

            //if (!int.TryParse(s, out x))
            //{
            //    Console.ForegroundColor = ConsoleColor.Red;
            //    Console.WriteLine("Invalid input. Please enter a valid integer.");
            //    return;
            //}

            //{
            //    bool fInRange = (x > a) && (x < b);

            //    // скорочений варіант
            //    if (fInRange)
            //    {
            //        Console.WriteLine($"{x} is in ({a}, {b})");
            //    }

            //    // повний варіант
            //    if (fInRange)
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"{x} is in ({a}, {b})");
            //    }
            //    else
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine($"{x} is not in ({a}, {b})");
            //    }
            //}

            //{
            //    // скорочений варіант
            //    if ((x > a) && (x < b))
            //    {
            //        Console.WriteLine($"{x} is in ({a}, {b})");
            //    }

            //    // повний варіант
            //    if ((x > a) && (x < b))
            //    {
            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"{x} is in ({a}, {b})");
            //    }
            //    else
            //    {
            //        Console.ForegroundColor = ConsoleColor.Red;
            //        Console.WriteLine($"{x} is not in ({a}, {b})");
            //    }
            //}

            //int minValue = x;

            //if (a < minValue)
            //{
            //    minValue = a;
            //}
            //else if (b < minValue)
            //{
            //    minValue = b;
            //}

            //Console.WriteLine($"The minimum value is: {minValue}");

            #endregion

            #region Оператор множинного вибору            

            {
                Console.Write("Enter direction (<-1 / 2->/ 3^ / 4v): ");
                string s1 = Console.ReadLine();
                int direction = 1;

                if (!int.TryParse(s1, out direction))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a wrong direction.");
                    return;
                }

                switch (direction)
                {
                    case 1:
                        Console.WriteLine("Left");
                        break;
                    case 2:
                        Console.WriteLine("Right");
                        break;
                    case 3:
                        Console.WriteLine("Up");
                        break;
                    case 4:
                        Console.WriteLine("Down");
                        break;
                    default:
                        Console.WriteLine("Invalid direction.");
                        break;
                }
            }

            {
                Console.Write("Enter direction (Left/ Right/ Up/ Down): ");
                string s1 = Console.ReadLine();
                Direction currentDirection = Direction.Left;

                if (!Enum.TryParse(s1, true, out currentDirection))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a wrong direction.");
                    return;
                }

                switch (currentDirection)
                {
                    case Direction.Left:
                        Console.WriteLine("<");
                        break;
                    case Direction.Right:
                        Console.WriteLine(">");
                        break;
                    case Direction.Up:
                        Console.WriteLine("^");
                        break;
                    case Direction.Down:
                        Console.WriteLine("v");
                        break;
                    case Direction.None:
                    default:
                        Console.WriteLine("Invalid direction.");
                        break;
                }
            }

            ConsoleColor color = ConsoleColor.White;

            switch (color)
            {
                case ConsoleColor.Black:
                    break;
                case ConsoleColor.DarkBlue:
                    break;
                case ConsoleColor.DarkGreen:
                    break;
                case ConsoleColor.DarkCyan:
                    break;
                case ConsoleColor.DarkRed:
                    break;
                case ConsoleColor.DarkMagenta:
                    break;
                case ConsoleColor.DarkYellow:
                    break;
                case ConsoleColor.Gray:
                    break;
                case ConsoleColor.DarkGray:
                    break;
                case ConsoleColor.Blue:
                    break;
                case ConsoleColor.Green:
                    break;
                case ConsoleColor.Cyan:
                    break;
                case ConsoleColor.Red:
                    break;
                case ConsoleColor.Magenta:
                    break;
                case ConsoleColor.Yellow:
                    break;
                case ConsoleColor.White:
                    break;
                default:
                    break;
            }

            #endregion


            #region summa in range [a, b]

            {
                int sumInRange = 0;

                int currentValue = a;
                while (currentValue <= b)
                {
                    sumInRange += currentValue;

                    currentValue = currentValue + 1;  //currentValue++;
                                                      //Console.WriteLine($"Sum of numbers in range [{a}, {b}]: {sumInRange}");
                }

                Console.WriteLine($"Sum of numbers in range [{a}, {b}]: {sumInRange}");
            }

            {
                int sumInRange = 0;

                int currentValue = a;
                do
                {
                    sumInRange += currentValue;

                    currentValue = currentValue + 1;  //currentValue++;
                                                      //Console.WriteLine($"Sum of numbers in range [{a}, {b}]: {sumInRange}");
                }
                while (currentValue <= b) ;

                Console.WriteLine($"Sum of numbers in range [{a}, {b}]: {sumInRange}");
            }

            //for (int i = 0; i < 10; i++)
            //{

            //}

            //for (int i = 10 - 1; i >= 0; i--)
            //{

            //}


            int sumInRange2 = 0;

            for (int i = a; i <= b; i++)
            {
                sumInRange2 += i;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Sum of numbers in range [{a}, {b}]: {sumInRange2}");

            //break;
            //continue;

            #endregion

            #region Arrays

            int[] source3;

            int[] source2 = new int[112];

            int[] source = new int[] { -11, 22, -132, 434, -54 };

            int[] sourceCopy = (int[])source.Clone();

            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < source.Length; i++)
            {
                Console.WriteLine($"source[{i}] = {source[i]}");
            }

            Array.Sort(source);

            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < source.Length; i++)
            {
                Console.WriteLine($"source[{i}] = {source[i]}");
            }

            Array.Reverse(source);

            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < source.Length; i++)
            {
                Console.WriteLine($"source[{i}] = {source[i]}");
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < sourceCopy.Length; i++)
            {
                Console.WriteLine($"sourceCopy[{i}] = {sourceCopy[i]}");
            }

            #endregion


            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}
