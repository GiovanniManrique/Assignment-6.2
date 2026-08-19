Console.Write("Enter the size of the stack: ");
int size = int.Parse(Console.ReadLine()!);

ArrayStack stack = new ArrayStack(size);
int choice = 0;

while (choice != 4)
{
    Console.WriteLine();
    Console.WriteLine("1. Push");
    Console.WriteLine("2. Pop");
    Console.WriteLine("3. Display stack");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");
    choice = int.Parse(Console.ReadLine()!);

    switch (choice)
    {
        case 1:
            Console.Write("Enter the value to push: ");
            int value = int.Parse(Console.ReadLine()!);
            stack.Push(value);
            break;

        case 2:
            stack.Pop();
            break;

        case 3:
            stack.Display();
            break;

        case 4:
            Console.WriteLine("Program ended.");
            break;

        default:
            Console.WriteLine("Please enter a choice from 1 to 4.");
            break;
    }
}

class ArrayStack
{
    private int[] items;
    private int top;

    public ArrayStack(int size)
    {
        items = new int[size];
        top = -1;
    }

    public void Push(int value)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("The stack is full.");
            return;
        }

        top++;
        items[top] = value;
        Console.WriteLine($"{value} was pushed onto the stack.");
    }

    public void Pop()
    {
        if (top == -1)
        {
            Console.WriteLine("The stack is empty.");
            return;
        }

        int removedValue = items[top];
        top--;
        Console.WriteLine($"{removedValue} was popped from the stack.");
    }

    public void Display()
    {
        if (top == -1)
        {
            Console.WriteLine("The stack is empty.");
            return;
        }

        Console.WriteLine("Stack from top to bottom:");

        for (int i = top; i >= 0; i--)
        {
            Console.WriteLine(items[i]);
        }
    }
}
