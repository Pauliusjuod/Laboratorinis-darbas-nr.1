using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Linq;
using System.Web;
using Lab3;
namespace Lab3
{
    /// <summary>
    /// Represents a Rectangle object with coordinates and calculation methods.
    /// </summary>
    public class Rectangle: IEquatable<Rectangle>, IComparable<Rectangle>, IFormating
    {
        public string Name { get; set; }
        public int UpX { get; set; } // Upper-left corner X coordinate
        public int UpY { get; set; } // Upper-left corner Y coordinate
        public int LowX { get; set; } // Lower-right corner X coordinate
        public int LowY { get; set; } // Lower-right corner Y coordinate
        public string Header { get { return string.Format("| {0,-25} | {1,-40} | {2,-10} |", "Pavadinimas", "Koordinates x1,y1,x2,y2", "Plotas"); } }
        // Private fields to store calculated side lengths
        private int BorderX;
        private int BorderY;
        /// <summary>
        /// Default parameterless constructor.
        /// </summary>
        public Rectangle()
        {

        }
        /// <summary>
        /// Parameterized constructor to initialize a rectangle and calculate its side lengths.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="upX"></param>
        /// <param name="upY"></param>
        /// <param name="lowX"></param>
        /// <param name="lowY"></param>
        public Rectangle(string name, int upX, int upY, int lowX, int lowY)
        {
            Name = name;
            UpX = upX;
            UpY = upY;
            LowX = lowX;
            LowY = lowY;
            BorderX = Math.Abs(lowX - upX);
            BorderY = Math.Abs(lowY - upY);
        }
        /// <summary>
        /// Calculates the area of the rectangle.
        /// </summary>
        /// <returns></returns>
        public double Area()
        {
            double area = 0;
            area = BorderX * BorderY;// Area formula: Width * Height
            return area;
        }
        public override string ToString()
        {
            return string.Format($"| {Name,-25} | {" ",23}{UpX,3},{UpY,3}; {LowX,3}, {LowY,3} | {Area(),10} |");
        }
        public static bool operator >(Rectangle left, Rectangle right)
        {
            int ip = String.Compare(left.Name, right.Name, StringComparison.CurrentCulture);
            return ip > 0;
        }
        public static bool operator <(Rectangle left, Rectangle right)
        {
            int ip = String.Compare(right.Name, left.Name, StringComparison.CurrentCulture);
            return ip > 0;
        }
        public bool Equals(Rectangle other)
        {
            return Name == other.Name;
        }
        public int CompareTo(Rectangle other)
        {
            return Name.CompareTo(other.Name);
        }
        public TableRow GetTableHeader()
        {
            TableRow headerRow = new TableRow();
            TableCell headerCell = new TableHeaderCell { Text = "Pavadinimas" };
            headerRow.Cells.Add(headerCell);
            headerCell = new TableHeaderCell { Text = "Virsutinio kairiojo kampo koord. x, y" };
            headerRow.Cells.Add(headerCell);
            headerCell = new TableHeaderCell { Text = "Apatinio desiniojo kampo koord. x, y" };
            headerRow.Cells.Add(headerCell);
            return headerRow;
        }
        public TableRow GetTableRow()
        {
            TableRow row = new TableRow();
            TableCell nr = new TableCell { Text = Name };
            row.Cells.Add(nr);
            nr = new TableCell { Text = UpX.ToString() + "; " + UpY.ToString() };
            row.Cells.Add(nr);
            nr = new TableCell { Text = LowX.ToString() + "; " + LowY.ToString() };
            row.Cells.Add(nr);
            return row;
        }
    }
}