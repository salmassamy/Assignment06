using System;

namespace Assignment06
{
    internal class Point3D : ICloneable, IComparable<Point3D>
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public Point3D() : this(0, 0, 0) { }

        public Point3D(int x, int y) : this(x, y, 0) { }

        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, null) && ReferenceEquals(p2, null)) return true;
            if (ReferenceEquals(p1, null) || ReferenceEquals(p2, null)) return false;
            return (p1.X == p2.X && p1.Y == p2.Y && p1.Z == p2.Z);
        }

        public static bool operator !=(Point3D p1, Point3D p2) => !(p1 == p2);

        public override bool Equals(object obj)
        {
            return obj is Point3D p && this == p;
        }

        public override int GetHashCode() => (X, Y, Z).GetHashCode();

        public object Clone()
        {
            return new Point3D(this.X, this.Y, this.Z);
        }
        public int CompareTo(Point3D other)
        {
            if (this.X != other.X)
                return this.X.CompareTo(other.X);
            else
                return this.Y.CompareTo(other.Y);
        }
    }
}
