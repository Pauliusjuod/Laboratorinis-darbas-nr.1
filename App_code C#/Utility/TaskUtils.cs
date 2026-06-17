using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab3
{
    /// <summary>
    /// Utility class containing static methods for geometric processing and list analysis. 
    /// </summary>
    public class TaskUtils
    {
        /// <summary>
        /// Finds rectangles that contain exactly one vertex (corner) of a triangle. 
        /// </summary>
        /// <param name="rec1">Linked list of Rectangle objects to check</param>
        /// <param name="tri1">Linked list of Triangle objects to check against</param>
        /// <returns></returns>
        public static LinkedList<SelectedRectangle> FindRectanglesWithOneCorner(LinkedList<Rectangle> rec1, LinkedList<Triangle> tri1)
        {
            if (rec1 != null && tri1 != null)
            {
                int count = 0;// Number of vertices of a specific triangle inside a rectangle
                int countnumber = 0;// Number of triangles that have points inside a specific rectangle
                SelectedRectangle selected = null;
                LinkedList<SelectedRectangle> result = new LinkedList<SelectedRectangle>();
                foreach(Rectangle rec in rec1)
                {
                    countnumber = 0;
                    selected = null;
                    // Get current rectangle boundaries
                    int x1 = rec.UpX;
                    int y1 = rec.UpY;
                    int x2 = rec.LowX;
                    int y2 = rec.LowY;
                    foreach(Triangle triangle in tri1)
                    {
                        count = 0;
                        //Triangle triangle = tri.GetInfo();
                        int angleX = 0;
                        int angleY = 0;
                        // Check Vertex 1
                        if (triangle.X1 > x1 && triangle.Y1 < y1 && triangle.X1 < x2 && triangle.Y1 > y2)
                        {
                            count++;
                            angleX = triangle.X1;
                            angleY = triangle.Y1;
                        }
                        // Check Vertex 2
                        if (triangle.X2 > x1 && triangle.Y2 < y1 && triangle.X2 < x2 && triangle.Y2 > y2)
                        {
                            count++;
                            angleX = triangle.X2;
                            angleY = triangle.Y2;
                        }
                        // Check Vertex 3
                        if (triangle.X3 > x1 && triangle.Y3 < y1 && triangle.X3 < x2 && triangle.Y3 > y2)
                        {
                            count++;
                            angleX = triangle.X3;
                            angleY = triangle.Y3;
                        }
                        // If exactly one vertex of THIS triangle is inside the rectangle
                        if (count == 1)
                        {
                            selected = new SelectedRectangle(rec, triangle.Name, angleX, angleY);
                            countnumber++;
                        }
                        // If more than one vertex is inside, we still count this triangle as "interacting"
                        if (count > 1)
                        {
                            countnumber++;
                        }
                    }
                    // If only ONE triangle in total interacted with this rectangle, and it had exactly one point
                    if (countnumber == 1 && selected != null)
                    {
                        result.Append(selected);
                    }
                }
                return result;
            }
            return null;

        }
        /// <summary>
        /// Finds rectangles that fully contain at least one triangle (all 3 vertices inside). 
        /// </summary>
        /// <param name="rec1">List of rectangles to evaluate</param>
        /// <param name="tri">List of triangles to check for containment</param>
        /// <returns></returns>
        public static LinkedList<SelectedRectangle> FindRectanglesWithTrianglesInside(LinkedList<Rectangle> rec1, LinkedList<Triangle> tri)
        {
            if (rec1 != null && tri != null)
            {
                int count = 0;
                int countnumber = 0;
                SelectedRectangle selected = null;
                LinkedList<SelectedRectangle> result = new LinkedList<SelectedRectangle>();
                foreach(Rectangle rec in rec1)
                {
                    countnumber = 0;
                    selected = null;
                    int x1 = rec.UpX;
                    int y1 = rec.UpY;
                    int x2 = rec.LowX;
                    int y2 = rec.LowY;
                    foreach(Triangle triangle in tri)
                    {
                        count = 0;
                        //Triangle triangle = tri.GetInfo();
                        if (triangle.X1 > x1 && triangle.Y1 < y1 && triangle.X1 < x2 && triangle.Y1 > y2)
                        {
                            count++;
                        }
                        if (triangle.X2 > x1 && triangle.Y2 < y1 && triangle.X2 < x2 && triangle.Y2 > y2)
                        {
                            count++;
                        }
                        if (triangle.X3 > x1 && triangle.Y3 < y1 && triangle.X3 < x2 && triangle.Y3 > y2)
                        {
                            count++;
                        }
                        // count == 3 means the entire triangle is inside
                        if (count == 3)
                        {
                            selected = new SelectedRectangle(rec, triangle);
                            countnumber++;
                        }
                    }
                    // Append if exactly one triangle was found fully inside this rectangle
                    if (countnumber == 1 && selected != null)
                    {
                        result.Append(selected);
                    }
                }
                return result;
            }
            return null;
        }
        /// <summary>
        /// Finds the rectangle with the largest area in the list.
        /// </summary>
        /// <param name="rec1">Linked list of Rectangle objects</param>
        /// <returns></returns>
        public static Rectangle FindBiggestAreaRectangle(LinkedList<Rectangle> rec1)
        {
            if (rec1 != null)
            {
                Rectangle biggest = new Rectangle();
                double area = 0;
                foreach(Rectangle rec in rec1)
                {
                    if (rec.Area() > area)
                    {
                        area = rec.Area();
                        biggest = rec;
                    }
                }
                return biggest;
            }
            return null;
        }
        /// <summary>
        /// Finds the triangle with the largest area in the list. 
        /// </summary>
        /// <param name="rec">Linked list of Triangle objects</param>
        /// <returns></returns>
        public static Triangle FindBiggestAreaTriangle(LinkedList<Triangle> rec1)
        {
            if (rec1 != null)
            {
                Triangle biggest = new Triangle();
                double area = 0;
                foreach(Triangle rec in rec1)
                {
                    if (rec.Area() > area)
                    {
                        area = rec.Area();
                        biggest = rec;
                    }
                }
                return biggest;
            }
            return null;
        }
        /// <summary>
        /// Compares the area of a rectangle and a triangle. 
        /// </summary>
        /// <param name="rec">The Rectangle to measure</param>
        /// <param name="tri">The Triangle to measure</param>
        /// <returns></returns>
        public static double AreaComparison(Rectangle rec, Triangle tri)
        {
            double areaRec = 0;
            double areaTri = 0;
            if(rec != null)
            {
                areaRec = rec.Area();
            }
            if (tri != null)
            {
                areaTri = tri.Area();
            }
            double comparison = areaRec - areaTri;
            return comparison;
        }
        /// <summary>
        /// Searches for a triangle by its name and returns a deep copy of it. 
        /// </summary>
        /// <param name="name">The name identifier to search for</param>
        /// <param name="list">The list of triangles to search in</param>
        /// <returns></returns>
        public static Triangle Find(string name, LinkedList<Triangle> list)
        {
            Triangle copy = new Triangle();
            foreach(Triangle tri in list)
            {
                if(tri.Name == name)
                {
                    return copy = new Triangle(tri.Name, tri.X1, tri.Y1, tri.X2, tri.Y2, tri.X3, tri.Y3);
                }
            }
            return null;
        }
    }
}