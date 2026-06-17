using Lab3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Lab3
{
    /// <summary>
    /// Represents a selection result that links a Rectangle with either a specific point or a Triangle.
    /// </summary>
    public class SelectedRectangle : IComparable<SelectedRectangle>, IEquatable<SelectedRectangle>, IFormating
    {
        public string Name {  get; set; }
        public Rectangle RectangleData { get; set; }// The primary Rectangle object
        public Triangle TriangleData { get; set; }// The related Triangle object(if applicable)
        public string TriangleName { get; set; }// Name of the triangle or associated identifier
        public int X { get; set; }// X coordinate of a specific point
        public int Y { get; set; }// Y coordinate of a specific point
        public bool SinglePoint { get; set; }// Flag to distinguish if the object represents a single point or a full Triangle
        public string Header { get { return string.Format("| {0,-10} | {1,-15} | {2,-15} | {3,-15} |", "Staciakampio pavadinimas", "Staciakampio kampu koordinates", "Trikampio pavadinimas", "Trikampio kampo koordinates"); } }
        /// <summary>
        /// Default constructor for creating an empty instance.
        /// </summary>
        public SelectedRectangle()
        {

        }
        /// <summary>
        /// Constructor used when a Rectangle is associated with a single specific point. 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="triangleName"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public SelectedRectangle(Rectangle data, string triangleName, int x, int y)
        {
            SinglePoint = true;
            TriangleData = null;
            this.RectangleData = data;
            TriangleName = triangleName;
            this.X = x;
            this.Y = y;
        }
        /// <summary>
        /// Constructor used when a Rectangle is associated with a Triangle object. 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="data1"></param>
        public SelectedRectangle(Rectangle data, Triangle data1)
        {
            SinglePoint = false;
            this.RectangleData = data;
            this.TriangleData = data1;
            this.TriangleName = data1.Name;
        }
        public override string ToString()
        {
            if (SinglePoint)
            {
                return string.Format($"| {RectangleData.Name,-24} | {" ",14}{RectangleData.UpX,3},{RectangleData.UpY,3}; {RectangleData.LowX,3},{RectangleData.LowX,3} | {TriangleName,-21} | {" ",20}{X,3},{Y,3} |");
            }
            else
            {
                return string.Format($"| {RectangleData.Name,-24} | {" ",14}{RectangleData.UpX,3},{RectangleData.UpY,3}; {RectangleData.LowX,3},{RectangleData.LowY,3} | {TriangleData.Name,-21} | {" ",8}{TriangleData.X1,3},{TriangleData.Y1,3}; {TriangleData.X2,3},{TriangleData.Y2,3}; {TriangleData.X3,3},{TriangleData.Y3,3} |");
            }
        }
        public bool Equals( SelectedRectangle other)
        {
            return RectangleData.Name == other.RectangleData.Name;
        }
        public int CompareTo(SelectedRectangle other)
        {
            int comparison = RectangleData.Name.CompareTo(other.RectangleData.Name);
            if(comparison < 0)
            {
                return comparison;
            }
            if(comparison == 0)
            {
                int comp = TriangleName.CompareTo(other.TriangleName);
                if(comp < 0)
                {
                    return comp;
                }
            }
            return 0;
        }
        public TableRow GetTableHeader()
        {
            if (SinglePoint)
            {
                TableRow headerRow = new TableRow();
                TableCell headerCell = new TableHeaderCell { Text = "Pavadinimas" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Virsutinio kairiojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Apatinio desiniojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Pavadinimas" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Trikampio kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                return headerRow;
            }
            else
            {
                TableRow headerRow = new TableRow();
                TableCell headerCell = new TableHeaderCell { Text = "Pavadinimas" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Virsutinio kairiojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Apatinio desiniojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Trikampio pavadinimas" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Pirmojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Antrojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                headerCell = new TableHeaderCell { Text = "Treciojo kampo koord. x, y" };
                headerRow.Cells.Add(headerCell);
                return headerRow;
            }
        }
        public TableRow GetTableRow()
        {
            if (SinglePoint)
            {
                TableRow row = new TableRow();
                TableCell nr = new TableCell { Text = RectangleData.Name };
                row.Cells.Add(nr);
                nr = new TableCell { Text = RectangleData.UpX.ToString() + "; " + RectangleData.UpY.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = RectangleData.LowX.ToString() + "; " + RectangleData.LowY.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = TriangleName.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = X.ToString() + "; " + Y.ToString() };
                row.Cells.Add(nr);
                return row;
            }
            else
            {
                TableRow row = new TableRow();
                TableCell nr = new TableCell { Text = RectangleData.Name };
                row.Cells.Add(nr);
                nr = new TableCell { Text = RectangleData.UpX.ToString() + "; " + RectangleData.UpY.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = RectangleData.LowX.ToString() + "; " + RectangleData.LowY.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = TriangleData.Name };
                row.Cells.Add(nr);
                nr = new TableCell { Text = TriangleData.X1.ToString() + "; " + TriangleData.Y1.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = TriangleData.X2.ToString() + "; " + TriangleData.Y2.ToString() };
                row.Cells.Add(nr);
                nr = new TableCell { Text = TriangleData.X3.ToString() + "; " + TriangleData.Y3.ToString() };
                row.Cells.Add(nr);
                return row;
            }
        }
    }
}