using Lab3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Lab3
{
    /// <summary>
    /// Utility class for handling file input (reading) and output (writing) operations. 
    /// </summary>
    public class InOutUtils
    {
        /// <summary>
        /// Reads rectangle data from a specified text file.
        /// </summary>
        /// <param name="filename">The full path to the data file</param>
        /// <returns></returns>
        public static LinkedList<Rectangle> ReadRectangles(string filename)
        {
            LinkedList<Rectangle> rectList = new LinkedList<Rectangle>();
            using (StreamReader sr = new StreamReader(filename))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');
                    string name = parts[0];
                    int upx = int.Parse(parts[1]);
                    int upy = int.Parse(parts[2]);
                    int lowx = int.Parse(parts[3]);
                    int lowy = int.Parse(parts[4]);
                    Rectangle rec = new Rectangle(name, upx, upy, lowx, lowy);
                    rectList.Append(rec);
                }
            }
            return rectList;
        }
        /// <summary>
        /// Reads triangle data from a specified text file
        /// </summary>
        /// <param name="filename">The full path to the data file</param>
        /// <returns></returns>
        public static LinkedList<Triangle> ReadTriangles(string filename)
        {
            LinkedList<Triangle> triangleList = new LinkedList<Triangle>();
            using (StreamReader sr = new StreamReader(filename))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');
                    string name = parts[0];
                    int x1 = int.Parse(parts[1]);
                    int y1 = int.Parse(parts[2]);
                    int x2 = int.Parse(parts[3]);
                    int y2 = int.Parse(parts[4]);
                    int x3 = int.Parse(parts[5]);
                    int y3 = int.Parse(parts[6]);
                    Triangle triangle = new Triangle(name, x1, y1, x2, y2, x3, y3);
                    triangleList.Append(triangle);
                }
            }
            return triangleList;
        }

        /// <summary>
        /// Prints a generic collection of objects implementation IComparable and IFormating to a text file. 
        /// </summary>
        /// <typeparam name="type">The type of items in the list</typeparam>
        /// <param name="filename">The path to the result file</param>
        /// <param name="list">The collection to be printed</param>
        /// <param name="header">A descriptive title for the table</param>
        public static void PrintToTxt<type>(string filename, IEnumerable<type> list, string header) where type: IComparable<type>, IFormating, new()
        {
            using (StreamWriter write = File.AppendText(filename))
            {
                string lines = new string('-', 85);
                if(typeof(type) == typeof(Triangle))
                {
                    lines = new string('-', 133);
                }
                write.WriteLine(header);
                write.WriteLine(lines);
                write.WriteLine(new type().Header);
                write.WriteLine(lines);
                if (list != null)
                {
                    foreach (type data in list)
                    {
                        write.WriteLine(data.ToString());
                    }
                }
                write.WriteLine(lines);
            }
        }
        /// <summary>
        /// Writes the results for rectangles that associated with a single triangle vertex. 
        /// </summary>
        /// <param name="filename">The path to the result file.</param>
        /// <param name="rec1">The list of found SelectedRectangle objects.</param>
        /// <param name="header">A descriptive title for the section</param>
        public static void WriteSelectedDataToTxt(string filename, LinkedList<SelectedRectangle> rec1, string header)
        {
            string lines = new string('-', 115);
            using (StreamWriter write = File.AppendText(filename))
            {
                if (rec1 == null || rec1.GetCount() == 0)
                {
                    write.WriteLine(header);
                    write.WriteLine(lines);
                    write.WriteLine("Tokiu staciakampiu nera");
                    write.WriteLine();
                }
                else
                {
                    write.WriteLine(header);
                    write.WriteLine(lines);
                    write.WriteLine("| {0,-10} | {1,-15} | {2,-15} | {3,-15} |", "Staciakampio pavadinimas", "Staciakampio kampu koordinates", "Trikampio pavadinimas", "Trikampio kampo koordinates");
                    write.WriteLine(lines);
                    foreach (SelectedRectangle rec in rec1)
                    {
                        write.WriteLine(rec.ToString());
                    }
                    write.WriteLine(lines);
                    write.WriteLine();
                }
            }
        }

        /// <summary>
        /// Writes results for rectangles containing an entire triangle.
        /// </summary>
        /// <param name="filename">The path to the result file.</param>
        /// <param name="rec1">The list of found SelectedRectangle objects</param>
        /// <param name="header">A descriptive title for the section.</param>
        public static void WriteSelectedData2ToTxt(string filename, LinkedList<SelectedRectangle> rec1, string header)
        {
            string lines = new string('-', 121);
            using (StreamWriter write = File.AppendText(filename))
            {
                if (rec1 == null || rec1.GetCount() == 0)
                {
                    write.WriteLine(header);
                    write.WriteLine(lines);
                    write.WriteLine("Tokiu staciakampiu nera");
                    write.WriteLine();
                }
                else
                {
                    write.WriteLine(header);
                    write.WriteLine(lines);
                    write.WriteLine("| {0,-10} | {1,-15} | {2,-15} | {3,-21} |", "Staciakampio pavadinimas", "Staciakampio kampu koordinates", "Trikampio pavadinimas", "Trikampio triju kampu koordinates");
                    write.WriteLine(lines);
                    foreach (SelectedRectangle rec in rec1)
                    {
                        write.WriteLine(rec.ToString());
                    }
                    write.WriteLine(lines);
                }
            }
        }
        /// <summary>
        /// Compares the areas of the largest rectangle and triangle and prints the result. 
        /// </summary>
        /// <param name="comparison">The difference between areas</param>
        /// <param name="filename">The path to the result file</param>
        /// <param name="rectangles">True if rectangle data was available.</param>
        /// <param name="triangles">True if triangle data was available</param>
        public static void WriteAreaComparisonToTxt(double comparison, string filename, bool rectangles, bool triangles)
        {
            using (StreamWriter writer = File.AppendText(filename))
            {
                writer.WriteLine();
                writer.WriteLine("Plotu palyginimas:");
                writer.WriteLine();
                if (rectangles && triangles)
                {
                    if (comparison == 0)
                    {
                        writer.WriteLine("Didziausias staciakampis ir didziausias trikampis yra vienodo ploto");
                    }
                    else if (comparison > 0)
                    {
                        writer.WriteLine("Didziausias staciakampis yra didesnis uz didziausia trikampi {0} vienetais", comparison);
                    }
                    else
                    {
                        writer.WriteLine("Didziausias trikampis yra didesnis uz didziausia staciakampi {0} vienetais", Math.Abs(comparison));
                    }
                }
                else if (rectangles && !triangles)
                {
                    writer.WriteLine("Nera duomenu apie trikampiu plotus. Didziausio staciakampio plotas: {0}", comparison);
                }
                else if (!rectangles && triangles)
                {
                    writer.WriteLine("Nera duomenu apie staciakmpiu plotus. Didziausio trikampio plotas: {0}", Math.Abs(comparison));
                }
                else if (!rectangles && !triangles)
                {
                    writer.WriteLine("Nera duomenu");
                }
            }
        }
        /// <summary>
        /// Deletes the output file if it already exists to start fresh. 
        /// </summary>
        /// <param name="filename"></param>
        public static void Remove(string filename)
        {
            if (File.Exists(filename))
            {
                File.Delete(filename);
            }
        }
    }
}