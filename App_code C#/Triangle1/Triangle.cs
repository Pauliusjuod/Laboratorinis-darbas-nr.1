using Lab3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Lab3
{
    /// <summary>
    /// Represents a Triangle defined by three vertices (points) and provides geometric calculations. 
    /// </summary>
    public class Triangle: IComparable<Triangle>, IEquatable<Triangle>, IFormating
    {
        public string Name { get; set; }// The name/identifier of the triangle
        public int X1 { get; set; }// X coordinate of the first vertex
        public int Y1 { get; set; }// Y coordinate of the first vertex
        public int X2 { get; set; }// X coordinate of the second vertex
        public int Y2 { get; set; }// Y coordinate of the second vertex
        public int X3 { get; set; }// X coordinate of the third vertex
        public int Y3 { get; set; }// Y coordinate of the third vertex
        public string Header { get { return string.Format("| {0,-25} | {1,-15} | {2,-15} | {3,-15} | {4,-10} |", "Pavadinimas", "Pirmo kampo koordinates x,y", "Antro kampo koordinates x,y", "Trecio kampo koordinates x,y", "Plotas"); } }
        /// <summary>
        /// Default constructor for creating an uninitialized triangle. 
        /// </summary>
        public Triangle()
        {

        }
        /// <summary>
        /// Parameterized constructor to initialize the triangle with a name and three points. 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        public Triangle(string name, int x1, int y1, int x2, int y2, int x3, int y3)
        {
            Name = name;
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            X3 = x3;
            Y3 = y3;
        }
        /// <summary>
        /// Calculates the area of the triangle
        /// </summary>
        /// <returns></returns>
        public double Area()
        {
            double area = 0;
            area = 0.5 * Math.Abs(X1 * (Y2 - Y3) + X2 * (Y3 - Y1) + X3 * (Y1 - Y2));
            return area;
        }
        public override string ToString()
        {
            return string.Format($"| {Name,-25} | {" ",19}{X1,3}, {Y1,3} | {" ",19}{X2,3}, {Y2,3} | {" ",20}{X3,3}, {Y3,3} | {Area(),10} |");
        }
        public static bool operator >(Triangle left, Triangle right)
        {
            int ip = String.Compare(left.Name, right.Name, StringComparison.CurrentCulture);
            return ip > 0;
        }
        public static bool operator <(Triangle left, Triangle right)
        {
            int ip = String.Compare(right.Name, left.Name, StringComparison.CurrentCulture);
            return ip > 0;
        }
        public bool Equals(Triangle other)
        {
            return Name == other.Name;
        }
        public bool Equals(string name)
        {
            return this.Name.Equals(name.Trim());
        }
        public int CompareTo(Triangle other)
        {
            return Name.CompareTo(other.Name);
        }
        public TableRow GetTableHeader()
        {
            TableRow headerRow = new TableRow();
            TableCell headerCell = new TableHeaderCell { Text = "Pavadinimas" };
            headerRow.Cells.Add(headerCell);
            headerCell = new TableHeaderCell { Text = "Pirmojo kampo koord. x, y" };
            headerRow.Cells.Add(headerCell);
            headerCell = new TableHeaderCell { Text = "Antrojo kampo koord. x, y" };
            headerRow.Cells.Add(headerCell);
            headerCell = new TableHeaderCell { Text = "Treciojo kampo koord. x, y" };
            headerRow.Cells.Add(headerCell);
            return headerRow;
        }
        public TableRow GetTableRow()
        {
            TableRow row = new TableRow();
            TableCell nr = new TableCell { Text = Name };
            row.Cells.Add(nr);
            nr = new TableCell { Text = X1.ToString() + "; " + Y1.ToString() };
            row.Cells.Add(nr);
            nr = new TableCell { Text = X2.ToString() + "; " + Y2.ToString() };
            row.Cells.Add(nr);
            nr = new TableCell { Text = X3.ToString() + "; " + Y3.ToString() };
            row.Cells.Add(nr);
            return row;
        }
        public override bool Equals(object obj)
        {
            if (obj is Triangle other)
            {
                return this.Name.Trim().Equals(other.Name.Trim());
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Name?.GetHashCode() ?? 0;
        }
    }
}