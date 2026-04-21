using System;
/*
    1 2lb bag =  5.50
    
    Boxes:
    large = 20 2lb bags (3.00)
    medium = 10 2lb bags (2.50)
    small = 5 2lb bags (2.00)


*/
namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int order = 52;

            int large = order / 20;
            int medium = 0;
            int small = 0;
            int newOrder1, newOrder2;
            double total = (order * 5.50);

            if (large >= 1)
            {
                total += (large * 3.00);
                newOrder1 = order - (large * 20);
                medium = newOrder1 / 10;
                if (medium >= 1)
                {
                    total += (medium * 2.50);
                    newOrder2 = newOrder1 - (medium * 10);
                    small = newOrder2 / 5;
                    // Console.WriteLine(newOrder2);

                    if (newOrder2 < 10 && newOrder2 > 5)
                    {
                        total += (2 * 2.00);
                        small = 2;
                        // Console.WriteLine("3");
                    }
                    else if (newOrder2 <= 5 && newOrder2 != 0)
                    {
                        total += 2.00;
                        small = 1;
                        // Console.WriteLine("1");
                    }
                }
                else // medium < 1
                {


                    small = newOrder1 / 5;
                    // Console.WriteLine("hiiiiiiiii");
                    if (newOrder1 < 10 && newOrder1 > 5)
                    {
                        total += (2 * 2.00);
                        small = 2;
                        // Console.WriteLine("3");
                    }
                    else if (newOrder1 <= 5 && newOrder1 != 0)
                    {
                        total += 2.00;
                        small = 1;
                        // Console.WriteLine("1");
                    }
                }
            }
            else
            {
                total += (large * 3.00);
                newOrder1 = order - (large * 20);
                medium = newOrder1 / 10;
                if (medium >= 1)
                {
                    total += (medium * 2.50);
                    newOrder2 = newOrder1 - (medium * 10);
                    small = newOrder2 / 5;
                    // Console.WriteLine(newOrder2);

                    if (newOrder2 < 10 && newOrder2 > 5)
                    {
                        total += (2 * 2.00);
                        small = 2;
                        // Console.WriteLine("3");
                    }
                    else if (newOrder2 <= 5 && newOrder2 != 0)
                    {
                        total += 2.00;
                        small = 1;
                        // Console.WriteLine("1");
                    }
                }
                else // medium < 1
                {


                    small = newOrder1 / 5;
                    // Console.WriteLine("hiiiiiiiii");
                    if (newOrder1 < 10 && newOrder1 > 5)
                    {
                        total += (2 * 2.00);
                        small = 2;
                        // Console.WriteLine("3");
                    }
                    else if (newOrder1 <= 5 && newOrder1 != 0)
                    {
                        total += 2.00;
                        small = 1;
                        // Console.WriteLine("1");
                    }
                }
            }

            Console.WriteLine("""
            Number of Bags Ordered:{4}
            Box Used:
            Large  - {0}
            Medium - {1}
            Small  - {2}
            Your total cost is: ${3:N}
            """, large, medium, small, total, order);


        }
    }
}