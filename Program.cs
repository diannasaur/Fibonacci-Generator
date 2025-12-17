using System;

namespace FibonacciGenerator;

class Program
{
    static void Main(string[] args)
    {
        double a = 0;
        double b = 1;
        double next;

        //this for loop calculates the first 50 numbers in a fibonacci sequence
        for (int i = 0; i < 50; i++) 
        {
            next = a + b; //calulates the next fibonacci number
            Console.WriteLine(b); //prints current value of b

            //breaks the loop once the next value is greater than 39088169
            if (next > 39088169) 
            {
                break;
            }


            a = b; //a is assigned the value of b
            b = next; //b is assigned the value of next
        }
    }
}
