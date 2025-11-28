using System.Security.Cryptography;

namespace TaskNo2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            timetable();
            summing();
            counting();
            numfilter();
            bonus();
        }
        static void timetable()
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine("Expected output: 1*n=x, 2*n=y, 3*n=z, .........., 12*n=w \n");
            Console.WriteLine("Enter a number to have it's multiplication table: ");
            int x = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 12; i++)
            {
                int mul = i * x;
                Console.WriteLine($"{x} * {i} = {mul}");
            }
        }
        static void summing()
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine("Expected output: 1+2+3+4+5+6+7 ....... +n \n");
            Console.WriteLine("Enter a number to sum for 1 till it: ");
            int y = int.Parse(Console.ReadLine());
            int sum = 0;
            for (int i = 1; i <= y; i++) 
            {               
                sum += i;  
            }
            Console.WriteLine(sum);
        }
        static void counting()
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine("Expected output: Even number are:3 ....... Odd number are:6 \n");
            Console.WriteLine("How many numbers you want to insert: ");
            int z = int.Parse(Console.ReadLine());

            int[] nums = new int [z];
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine($"Enter a num{i+1}: ");
                nums[i] = int.Parse(Console.ReadLine());
            }
            //foreach (int i in nums)
               // Console.WriteLine(i);
            int even_nums = 0;
            int odd_nums = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                

                if (nums[i] %2 == 0)
                {
                    Console.WriteLine($"{nums[i]} is even");
                    even_nums++;
                }
                else
                {
                    Console.WriteLine($"{nums[i]} is odd");
                    odd_nums++;
                }
            }
            Console.WriteLine($"Even number are {even_nums}");
            Console.WriteLine($"Odd number are {odd_nums}");
        }
        static void numfilter()
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine("Expected output: Valid number entered are:5 ........ The total sum of the valid numbers is: 49 \n");
            int sum = 0;
            int valid_nums = 0;
            int[] numms = new int[10];

            Console.WriteLine("You are going to add 10 numbers.\n Go ahead.");

            for (int i = 0; i < numms.Length; i++)
            {
                Console.WriteLine($"Enter a num {i+1}:");
                numms[i] = int.Parse(Console.ReadLine());

                if (numms[i] == 999)
                {
                    Console.WriteLine("999 used to stop entering data.");
                    break;
                }
                    
                if (numms[i] < 0)
                {
                    Console.WriteLine("Negative numbers are skipped");
                    continue;
                }
                valid_nums++;
                sum += numms[i];
                

            }
            Console.WriteLine($"Valid number entered are: {valid_nums}");
            Console.WriteLine($"The total sum of the valid numbers is: {sum}");
        }
        static void bonus()
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine("Expected output: Your target indices are 0 and 4 \n");

            Console.WriteLine("Enter the length of the array: ");
            int n = int.Parse(Console.ReadLine());

            int[] nums = new int[n];
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine($"Enter a num{i + 1}: ");
                nums[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter the target");
            int target = int.Parse(Console.ReadLine());

            int[] indices = new int[2];
            for (int i = 0; i < nums.Length; i++) 
            {
                if (nums[i] == target)
                {
                    Console.WriteLine($"Your target index is {i}.");
                    break;
                }
                for (int j = i+1; j < nums.Length; j++)
                { 
                    if (nums[i] + nums[j] == target)
                    {
                        indices[0] = nums[i];
                        indices[1] = nums[j];
                        Console.WriteLine($"Your target indices are {i} and {j}");
                        
                    }
                }
            }
        }
    }
}