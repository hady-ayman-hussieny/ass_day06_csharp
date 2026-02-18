using System;
using System.Drawing;

namespace day06
{
    #region  for problem 01
    //public struct Point
    //{
    //    public double X { get; set; }
    //    public double Y { get; set; }

    //    public Point(double x, double y)
    //    {
    //        X = x;
    //        Y = y;
    //    }
    //    public override string ToString()
    //    {
    //        return $"({X}, {Y})";
    //    }
    //} 
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem 01

            //Point p1 = new Point(5.5, 10.2);
            //Point p2 = new Point();

            //Console.WriteLine($"Point 1: {p1}");
            //Console.WriteLine($"Point 2: {p2}");

            #endregion

            #region Question01
            //If a struct could inherit from another struct or class, the compiler
            //wouldn't know the exact size of the object. This would break the efficiency of the Stack.
            #endregion

            #region problem 02
            //typeA obj = new typeA();
            //Console.WriteLine(obj.H);
            //Console.WriteLine(obj.G);
            //obj.DisplayInternal();
            #endregion

            #region Question02
            //1. private (The Class Level)
            //2. protected (The Family Level)
            //3. internal (The Project Level)
            //4. public (The World Level)
            #endregion

            #region problem 03

            //Employee emp = new Employee(101, "Alice", 50000);

            //emp.SetName("Alice Smith");
            //Console.WriteLine($"Updated Name via Method: {emp.GetName()}");

            //emp.Salary = 55000;      // Valid update
            //emp.Salary = -1000;     // This will trigger our validation logic


            //Console.WriteLine("--- Final Employee Record ---");
            //Console.WriteLine($"ID: {emp.EmpId}");
            //Console.WriteLine($"Name: {emp.GetName()}");
            //Console.WriteLine($"Salary: ${emp.Salary}");
            #endregion

            #region Question03
            //1.Controlled Access
            //2.Maintenance and Change-Proofing
            //3.Reduced Complexity
            //4.Security
            #endregion

            #region problem 04

            //Point p1 = new Point(10);

            //Point p2 = new Point(25, 40);

            //Point p3 = new Point();

            //Console.WriteLine($"Point 1: {p1}"); // Output: (10, 0)
            //Console.WriteLine($"Point 2: {p2}"); // Output: (25, 40)
            //Console.WriteLine($"Point 3: {p3}"); // Output: (0, 0)

            #endregion

            #region Question04
            //1.The Purpose of a Struct Constructor
            //2.Mandatory Rules for Struct Constructors

            #endregion

            #region problem 05
        //    Point[] points = new Point[]
        //{
        //    new Point(5, 10),
        //    new Point(-3, 22),
        //    new Point(100, 0),
        //    new Point() // Default (0,0)
        //};

        //    Console.WriteLine("--- Displaying Points ---");

        //    foreach (var p in points)
        //    {
        //        Console.WriteLine(p);
        //    }
            #endregion

            #region Question05

            #endregion

            #region problem 06
            #endregion

            #region Question06

            #endregion

        }
    }
}
