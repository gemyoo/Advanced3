using System;
using System.Collections.Generic;

namespace Advanced3
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Example 1 - Reverse Queue using Stack
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);

            Console.WriteLine("Original Queue:");
            foreach (var item in queue)
                Console.Write(item + " ");
            Console.WriteLine();

            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)
                stack.Push(queue.Dequeue());

            while (stack.Count > 0)
                queue.Enqueue(stack.Pop());

            Console.WriteLine("Reversed Queue:");
            foreach (var item in queue)
                Console.Write(item + " ");
            Console.WriteLine();
            #endregion

            #region Example 2 - Balanced Parentheses Check
            Console.Write("Enter an expression with brackets: ");
            string expr = Console.ReadLine();

            if (IsBalanced(expr))
                Console.WriteLine("The expression is Balanced.");
            else
                Console.WriteLine("The expression is NOT Balanced.");
            #endregion
        }

        static bool IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in str)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0) return false;
                    char open = stack.Pop();
                    if ((c == ')' && open != '(') ||
                        (c == '}' && open != '{') ||
                        (c == ']' && open != '['))
                        return false;
                }
            }
            return stack.Count == 0;
        }
    }
}
