using System;

namespace Assignment06
{
    class Program1
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Project 1: Point3D Class");
            Point3D P = new Point3D(10, 10, 10);
            Console.WriteLine(P);

            // User input
            Console.WriteLine("Enter coordinates for P1 (x y z):");
            int x1 = int.Parse(Console.ReadLine());
            int y1 = int.Parse(Console.ReadLine());
            int z1 = int.Parse(Console.ReadLine());
            Point3D P1 = new Point3D(x1, y1, z1);

            Console.WriteLine("Enter coordinates for P2 (x y z):");
            int x2 = int.Parse(Console.ReadLine());
            int y2 = int.Parse(Console.ReadLine());
            int z2 = int.Parse(Console.ReadLine());
            Point3D P2 = new Point3D(x2, y2, z2);

            Console.WriteLine(P1 == P2 ? "P1 and P2 are Equal" : "P1 and P2 are NOT Equal");

            // Sorting
            Point3D[] points = {
                new Point3D(2,5,3),
                new Point3D(1,4,6),
                new Point3D(2,2,2),
                new Point3D(1,1,1)
            };
            Array.Sort(points);
            Console.WriteLine("Sorted Points:");
            foreach (var pt in points)
                Console.WriteLine(pt);

            // Cloning
            Point3D cloneP = (Point3D)P.Clone();
            Console.WriteLine("Cloned Point: " + cloneP);
        }
    }
}
