using Lab3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Lab3
{
    public partial class Forma1 : System.Web.UI.Page
    {
        /// <summary>
        /// A generic method to populate a Web UI Table with data from a collection. 
        /// </summary>
        /// <typeparam name="type">type of data</typeparam>
        /// <param name="list">The collection of data to display</param>
        /// <param name="table">The ASP.NET Table control to populate</param>
        /// <param name="label">The Label control used for error or status messages</param>
        protected void WriteToTable<type>(IEnumerable<type> list, Table table, Label label)where type:IComparable<type>, IFormating, new()
        {
            if (list == null && typeof(type) == typeof(Rectangle))
            {
                label.Text = "Nera staciakampiu duomenu";
                label.Visible = true;
            }
            else if(list == null && typeof(type) == typeof(Triangle))
            {
                label.Text = "Nera trikampiu duomenu";
                label.Visible = true;
            }
            else
            {
                table.Rows.Add(new type().GetTableHeader());
                foreach (type data in list)
                {
                    TableRow row = data.GetTableRow();
                    table.Rows.Add(row);
                }
            }
            table.Visible = true;
        }

        /// <summary>
        /// Displays rectangles that contain exactly one triangle corner. 
        /// </summary>
        /// <param name="rec1">Linked list of SelectedRectangle objects</param>
        /// <param name="table1">The target Table control</param>
        /// <param name="label">Label for describing the table content</param>
        public void WriteSelectedRectangles1Data(LinkedList<SelectedRectangle> rec1, Table table1, Label label)
        {
            if (rec1 == null || rec1.GetCount() == 0)
            {
                label.Text = "Staciakampiu, kuriu viduje yra vienas trikampio kampas, nera";
                label.Visible = true;
            }
            else
            {
                label.Text = "Staciakampiai, kuriu viduje yra vienas trikampio kampas";
                label.Visible = true;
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
                table1.Rows.Add(headerRow);
                foreach(SelectedRectangle rec in rec1)
                {
                    TableRow row = new TableRow();
                    SelectedRectangle rectangle = rec;
                    TableCell nr = new TableCell { Text = rectangle.RectangleData.Name };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.RectangleData.UpX.ToString() + "; " + rectangle.RectangleData.UpY.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.RectangleData.LowX.ToString() + "; " + rectangle.RectangleData.LowY.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.TriangleName.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.X.ToString() + "; " + rectangle.Y.ToString() };
                    row.Cells.Add(nr);
                    table1.Rows.Add(row);
                }
                table1.Visible = true;
            }
        }
        /// <summary>
        /// Displays rectangles that fully contain a triangle. 
        /// </summary>
        /// <param name="rec1">Linked list of SelectedRectangle objects representing full containment</param>
        /// <param name="table1">The target Table control</param>
        /// <param name="label">Label for describing the table content</param>
        public void WriteSelectedRectangles2Data(LinkedList<SelectedRectangle> rec1, Table table1, Label label)
        {
            if (rec1 == null || rec1.GetCount() == 0)
            {
                label.Text = "Staciakampiu, kuriu viduje yra po viena trikampi, nera";
                label.Visible = true;
            }
            else
            {
                label.Text = "Staciakampiai, kuriu viduje yra po viena trikampi";
                label.Visible = true;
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
                table1.Rows.Add(headerRow);
                foreach(SelectedRectangle rec in rec1)
                {
                    TableRow row = new TableRow();
                    SelectedRectangle rectangle = rec;
                    TableCell nr = new TableCell { Text = rectangle.RectangleData.Name };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.RectangleData.UpX.ToString() + "; " + rectangle.RectangleData.UpY.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.RectangleData.LowX.ToString() + "; " + rectangle.RectangleData.LowY.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.TriangleData.Name };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.TriangleData.X1.ToString() + "; " + rectangle.TriangleData.Y1.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.TriangleData.X2.ToString() + "; " + rectangle.TriangleData.Y2.ToString() };
                    row.Cells.Add(nr);
                    nr = new TableCell { Text = rectangle.TriangleData.X3.ToString() + "; " + rectangle.TriangleData.Y3.ToString() };
                    row.Cells.Add(nr);
                    table1.Rows.Add(row);
                }
                table1.Visible = true;
            }
        }
        /// <summary>
        /// Static method to update UI labels with the area comparison results. 
        /// </summary>
        /// <param name="comparison">The difference between areas</param>
        /// <param name="rectangles">Boolean flag indicating if any rectangles were processed</param>
        /// <param name="triangles">Boolean flag indicating if any triangles were processed</param>
        /// <param name="label1">Header label for the comparison section</param>
        /// <param name="label2">Detail label for the specific comparison result message</param>
        public static void WriteAreaComparison(double comparison, bool rectangles, bool triangles, Label label1, Label label2)
        {

            label1.Text = "Plotu palyginimas:";
            if (rectangles && triangles)
            {
                if (comparison == 0)
                {
                    label2.Text = "Didziausias staciakampis ir didziausias trikampis yra vienodo ploto";
                }
                else if (comparison > 0)
                {
                    label2.Text = "Didziausias staciakampis yra didesnis uz didziausia trikampi " + comparison + " vienetais";
                }
                else
                {
                    label2.Text = "Didziausias trikampis yra didesnis uz didziausia staciakampi " + Math.Abs(comparison) + " vienetais";
                }
            }
            else if (rectangles && !triangles)
            {
                label2.Text = "Nera duomenu apie trikampiu plotus. Didziausio staciakampio plotas: " + comparison;
            }
            else if (!rectangles && triangles)
            {
                label2.Text = "Nera duomenu apie staciakmpiu plotus. Didziausio trikampio plotas: " + Math.Abs(comparison);
            }
            else if (!rectangles && !triangles)
            {
                label2.Text = "Nera duomenu";
            }
            label1.Visible = true;
            label2.Visible = true;
        }
    }
}