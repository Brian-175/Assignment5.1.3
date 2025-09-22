using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        int[] nums = new int[5];
        for (int i = 0; i <= 4; i++)
        {
            Console.WriteLine("Enter an integer into a 5 element array:");
            nums[i] = Convert.ToInt32(Console.ReadLine());
        }

        bool duplicate = Duplicate(nums);

        Console.WriteLine(duplicate);

    }

    static bool Duplicate(int[] nums)
    {
        Dictionary<int, int> numbers = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (numbers.ContainsKey(num))
            {
                return true;

                
            }
            numbers[num] = 1;
        }
        return false;
        
    }
}

