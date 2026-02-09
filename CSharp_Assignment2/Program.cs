//namespace CSharp_Assignment2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            #region Question 1
//            Console.Write("Enter a number can be divided by 3 and 4 : ");
//            int num1 = int.Parse(Console.ReadLine());
//            if (num1 % 3 == 0 && num1 % 4 == 0)
//                Console.WriteLine("Yes");
//            else
//                Console.WriteLine("No");
//            #endregion

//            #region Question 2
//            Console.Write("Enter a number : " );
//            int num2 = int.Parse(Console.ReadLine());
//            if (num2 < 0)
//                Console.WriteLine("Negative");
//            else if (num2 > 0)
//                Console.WriteLine("Positive");
//            else
//                Console.WriteLine("Zero");
//            #endregion
            
//            #region Question 3
//            Console.Write("Enter three numbers (comma separated, e.g. 7,8,5): ");
//            string[] inputs = Console.ReadLine().Split(',');
//            int a = int.Parse(inputs[0]);
//            int b = int.Parse(inputs[1]);
//            int c = int.Parse(inputs[2]);

//            int max = Math.Max(a, Math.Max(b, c));
//            int min = Math.Min(a, Math.Min(b, c));

//            Console.WriteLine($"Max element = {max}");
//            Console.WriteLine($"Min element = {min}");
//            #endregion

//            #region Question 4
//            Console.Write("Enter a number: ");
//            int num3 = int.Parse(Console.ReadLine());
//            if (num3 % 2 == 0)
//                Console.WriteLine("Even");
//            else
//                Console.WriteLine("Odd");
//            #endregion

//            #region Question 5
//            Console.Write("Enter a character: ");
//            char ch = char.ToLower(Console.ReadKey().KeyChar);
//            Console.WriteLine();
//            if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
//                Console.WriteLine("vowel");
//            else
//                Console.WriteLine("Consonant");
//            #endregion

//            #region Question 6
//            Console.Write("Enter a number : ");
//            int num4 = int.Parse(Console.ReadLine());
//            for (int i = 1; i <= num4; i++)
//            {
//                Console.Write(i + (i == num4 ? "" : ", "));
//            }
//            Console.WriteLine("\n");
//            #endregion

//            #region Question 7
//            Console.Write("Enter a number : ");
//            int num5 = int.Parse(Console.ReadLine());
//            for (int i = 1; i <= 12; i++)
//            {
//                Console.Write((num5 * i) + " ");
//            }
//            Console.WriteLine("\n");
//            #endregion

//            #region Question 8
//            Console.Write("Enter a number : ");
//            int num6 = int.Parse(Console.ReadLine());
//            for (int i = 2; i <= num6; i+=2)
//            {
//                Console.Write(i + " ");
//            }
//            Console.WriteLine();
//            #endregion

//            #region Question 9
//            int Base, Power;
//            Console.Write("Enter Base : ");
//            Base = int.Parse(Console.ReadLine());
//            Console.Write("Enter Power : ");
//            Power =  int.Parse(Console.ReadLine());
//            int temp = Base;
//            for(int i = 1; i < Power; i++)
//            {
//                temp *= Base;
//            }
//            Console.WriteLine(temp);
//            #endregion

//            #region Question 10
//            Console.Write("Enter Marks of five subjects : ");
//            string[] marksStr = Console.ReadLine().Split(' ');
//            int sum = 0;
//            for (int i = 0; i < 5; i++)
//            {
//                sum += int.Parse(marksStr[i]);
//            }
//            double average = sum / 5.0;
//            Console.WriteLine($"Total marks = {sum}");
//            Console.WriteLine($"Average Marks = {average}");
//            Console.WriteLine($"Percentage = {average}\n"); // Assuming out of 100 per subject
//            #endregion

//            #region Question 11
//            Console.Write("Month Number : ");
//            int month = int.Parse(Console.ReadLine());
//            int days = 0;

//            switch (month)
//            {
//                case 1:
//                case 3:
//                case 5:
//                case 7:
//                case 8:
//                case 10:
//                case 12:
//                    days = 31;
//                    break;
//                case 4:
//                case 6:
//                case 9:
//                case 11:
//                    days = 30;
//                    break;
//                case 2:
//                    days = 28; // Ignoring leap year complexity for simple exercise
//                    break;
//                default:
//                    Console.WriteLine("Invalid month");
//                    return;
//            }
//            Console.WriteLine($"Days in Month : {days}\n");
//            #endregion

//            #region Question 12
//            Console.Write("Enter first number : ");
//            double num1 = double.Parse(Console.ReadLine());
//            Console.Write("Enter second number : ");
//            double num2 = double.Parse(Console.ReadLine());
//            Console.Write("Enter operator (+, -, *, /): ");
//            char op = Console.ReadKey().KeyChar;
//            Console.WriteLine();

//            switch (op)
//            {
//                case '+': Console.WriteLine($"Result: {num1 + num2}"); break;
//                case '-': Console.WriteLine($"Result: {num1 - num2}"); break;
//                case '*': Console.WriteLine($"Result: {num1 * num2}"); break;
//                case '/':
//                    if (num2 != 0) Console.WriteLine($"Result: {num1 / num2}");
//                    else Console.WriteLine("Cannot divide by zero");
//                    break;
//                default: Console.WriteLine("Invalid operator"); break;
//            }
//            #endregion

//            #region Question 13
//            Console.Write("Enter a string : ");
//            string inputStr = Console.ReadLine();
//            string reversedStr = "";
//            for (int i = inputStr.Length - 1; i >= 0; i--)
//            {
//                reversedStr += inputStr[i];
//            }
//            Console.WriteLine($"Reversed : {reversedStr}\n");
//            #endregion

//            #region Question 14
//            Console.Write("Enter an number : ");
//            int num = int.Parse(Console.ReadLine());
//            int reversedNum = 0;
//            while (num != 0)
//            {
//                int digit = num % 10;
//                reversedNum = reversedNum * 10 + digit;
//                num /= 10;
//            }
//            Console.WriteLine($"Reversed : {reversedNum}\n");
//            #endregion

//            #region Question 15
//            Console.Write("Input starting number : ");
//            int start = int.Parse(Console.ReadLine());
//            Console.Write("Input ending number : ");
//            int end = int.Parse(Console.ReadLine());

//            Console.Write("Prime numbers : ");
//            for (int i = start; i <= end; i++)
//            {
//                if (i < 2) continue; // 0 and 1 are not prime
//                bool isPrime = true;
//                for (int j = 2; j <= Math.Sqrt(i); j++)
//                {
//                    if (i % j == 0)
//                    {
//                        isPrime = false;
//                        break;
//                    }
//                }
//                if (isPrime) Console.Write(i + " ");
//            }
//            Console.WriteLine("\n");
//            #endregion

//            #region Question 16
//            Console.Write("Enter a number : ");
//            int decNum = int.Parse(Console.ReadLine());
//            string binaryStr = "";

//            // Handle 0 explicitly
//            if (decNum == 0) binaryStr = "0";

//            while (decNum > 0)
//            {
//                int remainder = decNum % 2;
//                binaryStr = remainder + binaryStr; // Prepend to reverse order
//                decNum /= 2;
//            }
//            Console.WriteLine($"Binary : {binaryStr}\n");
//            #endregion

//            #region Question 17
//            Console.WriteLine("Enter points (x, y) sequentially :");
//            // Simplified input for brevity
//            Console.Write("x1 : "); int x1 = int.Parse(Console.ReadLine());
//            Console.Write("y1 : "); int y1 = int.Parse(Console.ReadLine());
//            Console.Write("x2 : "); int x2 = int.Parse(Console.ReadLine());
//            Console.Write("y2 : "); int y2 = int.Parse(Console.ReadLine());
//            Console.Write("x3 : "); int x3 = int.Parse(Console.ReadLine());
//            Console.Write("y3 : "); int y3 = int.Parse(Console.ReadLine());

//            // Check slopes: (y2-y1)/(x2-x1) == (y3-y2)/(x3-x2)
//            // Cross multiply to avoid division by zero
//            if ((y2 - y1) * (x3 - x2) == (y3 - y2) * (x2 - x1))
//            {
//                Console.WriteLine("Points lie on a single straight line.\n");
//            }
//            else
//            {
//                Console.WriteLine("Points do NOT lie on a single straight line.\n");
//            }
//            #endregion

//            #region Question 18
//            Console.Write("Enter time taken (hours) : ");
//            double hours = double.Parse(Console.ReadLine());

//            if (hours >= 2 && hours <= 3)
//                Console.WriteLine("Highly Efficient");
//            else if (hours > 3 && hours <= 4)
//                Console.WriteLine("Increase Speed");
//            else if (hours > 4 && hours <= 5)
//                Console.WriteLine("Training Required");
//            else if (hours > 5)
//                Console.WriteLine("Leave the Company");
//            else
//                Console.WriteLine("Invalid input");
//            Console.WriteLine();
//            #endregion

//            #region Question 19
//            Console.Write("Enter size N : ");
//            int n = int.Parse(Console.ReadLine());

//            for (int i = 0; i < n; i++)
//            {
//                for (int j = 0; j < n; j++)
//                {
//                    if (i == j)
//                        Console.Write("1 ");
//                    else
//                        Console.Write("0 ");
//                }
//                Console.WriteLine(); // New line after each row
//            }
//            #endregion

//            #region Question 20
//            int[] arr1 = { 4, 2, 3, 4, 5 }; // Hardcoded for brevity; can replace with input loop
//            int sum = 0;
//            foreach (int num in arr1) sum += num;
//            Console.WriteLine($"Sum of elements of the array : {sum}\n");
//            #endregion

//            #region Question 21
//            int[] arrA = { 1, 3, 5, 7 };
//            int[] arrB = { 2, 4, 6, 8 };
//            int[] merged = new int[arrA.Length + arrB.Length];

//            int i = 0, j = 0, k = 0;
//            while (i < arrA.Length && j < arrB.Length)
//            {
//                if (arrA[i] < arrB[j]) merged[k++] = arrA[i++];
//                else merged[k++] = arrB[j++];
//            }
//            while (i < arrA.Length) merged[k++] = arrA[i++];
//            while (j < arrB.Length) merged[k++] = arrB[j++];

//            Console.WriteLine("Merged : " + string.Join(" ", merged) + "\n");
//            #endregion

//            #region Question 22
//            int[] arr22 = { 1, 2, 2, 3, 3, 3, 4 };
//            bool[] visited = new bool[arr22.Length];

//            for (int x = 0; x < arr22.Length; x++)
//            {
//                if (visited[x]) continue;

//                int count = 1;
//                for (int y = x + 1; y < arr22.Length; y++)
//                {
//                    if (arr22[x] == arr22[y])
//                    {
//                        visited[y] = true;
//                        count++;
//                    }
//                }
//                Console.WriteLine($"{arr22[x]} occurs {count} times");
//            }
//            Console.WriteLine();
//            #endregion

//            #region Question 23
//            int[] arr23 = { 5, 1, 9, 2, 8 };
//            int maxVal = arr23[0], minVal = arr23[0];
//            foreach (int num in arr23)
//            {
//                if (num > maxVal) maxVal = num;
//                if (num < minVal) minVal = num;
//            }
//            Console.WriteLine($"Max : {maxVal}, Min : {minVal}\n");
//            #endregion

//            #region Question 24
//            int[] arr24 = { 10, 20, 4, 45, 99, 17 };
//            int max1 = int.MinValue;
//            int max2 = int.MinValue;

//            foreach (int num in arr24)
//            {
//                if (num > max1)
//                {
//                    max2 = max1;
//                    max1 = num;
//                }
//                else if (num > max2 && num != max1)
//                {
//                    max2 = num;
//                }
//            }
//            Console.WriteLine($"Second Largest : {max2}\n");
//            #endregion

//            #region Question 25
//            Console.Write("Enter array size : ");
//            int n = int.Parse(Console.ReadLine());
//            int[] arr25 = new int[n];
//            Console.WriteLine("Enter elements :");
//            for (int x = 0; x < n; x++) arr25[x] = int.Parse(Console.ReadLine());

//            int maxDistance = 0;
//            // Check every element against every other element
//            for (int i = 0; i < n; i++)
//            {
//                for (int j = i + 1; j < n; j++)
//                {
//                    if (arr25[i] == arr25[j])
//                    {
//                        // Calculate distance: cells between them
//                        int distance = j - i - 1;
//                        if (distance > maxDistance)
//                            maxDistance = distance;
//                    }
//                }
//            }
//            Console.WriteLine($"Max distance : {maxDistance}\n");
//            #endregion

//            #region Question 26
//            Console.Write("Enter a sentence: ");
//            string sentence = Console.ReadLine(); // e.g., "this is a test"
//            string[] words = sentence.Split(' '); // Split by space
//            Array.Reverse(words); // Reverse the array of words
//            Console.WriteLine(string.Join(" ", words)); // Join back with space
//            Console.WriteLine();
//            #endregion

//            #region Question 27
//            int rows = 2, cols = 2; // Fixed size for example
//            int[,] firstArr = new int[rows, cols];
//            int[,] secondArr = new int[rows, cols];

//            Console.WriteLine("Enter 4 numbers for a 2x2 matrix:");
//            for (int r = 0; r < rows; r++)
//            {
//                for (int c = 0; c < cols; c++)
//                {
//                    Console.Write($"[{r},{c}]: ");
//                    firstArr[r, c] = int.Parse(Console.ReadLine());
//                }
//            }
//            // Copy logic
//            for (int r = 0; r < rows; r++)
//            {
//                for (int c = 0; c < cols; c++)
//                {
//                    secondArr[r, c] = firstArr[r, c];
//                }
//            }
//            Console.WriteLine("Second Array (Copied) :");
//            for (int r = 0; r < rows; r++)
//            {
//                for (int c = 0; c < cols; c++)
//                {
//                    Console.Write(secondArr[r, c] + " ");
//                }
//                Console.WriteLine();
//            }
//            Console.WriteLine();
//            #endregion

//            #region Question 28
//            int[] arr28 = { 10, 20, 30, 40 };
//            Console.Write("Original: 10 20 30 40\nReversed: ");
//            for (int i = arr28.Length - 1; i >= 0; i--)
//            {
//                Console.Write(arr28[i] + " ");
//            }
//            Console.WriteLine();
//            #endregion
//        }
//    }
//}

