Console.Write("Enter integers separated by spaces or commas: ");

string input = Console.ReadLine() ?? "";
string[] values = input
    .Trim('[', ']')
    .Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

int[] nums = new int[values.Length];

for (int i = 0; i < values.Length; i++)
{
    nums[i] = int.Parse(values[i]);
}

int[] answer = ProductExceptSelf(nums);

Console.Write("[");

for (int i = 0; i < answer.Length; i++)
{
    Console.Write(answer[i]);

    if (i < answer.Length - 1)
    {
        Console.Write(",");
    }
}

Console.WriteLine("]");

static int[] ProductExceptSelf(int[] nums)
{
    int[] answer = new int[nums.Length];
    int leftProduct = 1;

    // Store the product of all values to the left of each position.
    for (int i = 0; i < nums.Length; i++)
    {
        answer[i] = leftProduct;
        leftProduct = leftProduct * nums[i];
    }

    int rightProduct = 1;

    // Multiply by the product of all values to the right.
    for (int i = nums.Length - 1; i >= 0; i--)
    {
        answer[i] = answer[i] * rightProduct;
        rightProduct = rightProduct * nums[i];
    }

    return answer;
}
