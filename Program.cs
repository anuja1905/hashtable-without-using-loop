using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable products = new Hashtable();

        // Key = Product Name, Value = Price
        products.Add("Laptop", 55000);
        products.Add("Mobile", 20000);
        products.Add("Headphones", 2000);

        // without using loop 
        Console.WriteLine("Price of Laptop: " + products["Laptop"]);
        Console.WriteLine("Price of Mobile: " + products["Mobile"]);
        Console.WriteLine("Price of Headphones: " + products["Headphones"]);
    }
}