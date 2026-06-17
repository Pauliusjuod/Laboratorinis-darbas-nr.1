using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Lab3
{
    public partial class Forma1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            this.UnobtrusiveValidationMode = System.Web.UI.UnobtrusiveValidationMode.None;
            InOutUtils.Remove(Server.MapPath("App_Data/Results.txt"));
            if (!IsPostBack)
            {
                Session.Clear();
                string folderPath = Server.MapPath("~/App_Data/");
                if (System.IO.Directory.Exists(folderPath))
                {
                    foreach (string file in System.IO.Directory.GetFiles(folderPath))
                    {
                        if (!file.EndsWith("Results.txt"))
                            System.IO.File.Delete(file);
                    }
                }
            }

            if (Session["Rectangles"] != null)
            {
                WriteToTable<Rectangle>((LinkedList<Rectangle>)Session["Rectangles"], Table1, Label2);
            }

            if (Session["Triangles"] != null)
            {
                WriteToTable<Triangle>((LinkedList<Triangle>)Session["Triangles"], Table2, Label3);
            }
            if (Session["Rectangles"] != null && Session["Triangles"] != null)
            {
                Button3.Visible = true;
            }
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Session["Rectangles"] != null)
            {
                return;
            }
            if (!FileUpload1.HasFile || !IsPostBack && Session["Rectangles"] == null)
            {
                Label10.Text = "Ikelkite faila arba ikelkite faila su duomenimis";
                Label10.Visible = true;
                return;
            }
            string ext = System.IO.Path.GetExtension(FileUpload1.FileName).ToLower();
            if (FileUpload1.HasFile && ext != ".txt" )
            {
                Label10.Text = "Netinkamo formato failas";
                Label10.Visible = true;
                return;
            }
            if (FileUpload2.HasFile)
            {
                Button2_Click(sender, e);
            }
            Label10.Visible = false;

            string path = Server.MapPath("~/App_Data/" + FileUpload1.FileName);
            FileUpload1.SaveAs(path);

            LinkedList<Rectangle> rectangles = InOutUtils.ReadRectangles(path);

            Session["Rectangles"] = rectangles;

            InOutUtils.PrintToTxt<Rectangle>(Server.MapPath("App_Data/Results.txt"), rectangles, "Pradiniai staciakampiu duomenys");

            WriteToTable<Rectangle>(rectangles, Table1, Label2);
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            if (Session["Triangles"] != null)
            {
                return;
            }
            if (!FileUpload2.HasFile || !IsPostBack &&  Session["Triangles"] == null)
            {
                Label11.Text = "Ikelkite faila arba ikelkite faila su duomenimis";
                Label11.Visible = true;
                return;
            }
            string ext = System.IO.Path.GetExtension(FileUpload2.FileName).ToLower();
            if (ext != ".txt" )
            {
                Label11.Text = "Netinkamo formato failas";
                Label11.Visible = true;
                return;
            }
            
            Label11.Visible = false;

            string path = Server.MapPath("~/App_Data/" + FileUpload2.FileName);
            FileUpload2.SaveAs(path);

            LinkedList<Triangle> triangles = InOutUtils.ReadTriangles(path);

            Session["Triangles"] = triangles;

            InOutUtils.PrintToTxt<Triangle>(Server.MapPath("App_Data/Results.txt"), triangles, "Pradiniai trikampiu duomenys");

            WriteToTable<Triangle>(triangles, Table2, Label3);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (Session["Rectangles"] != null || Session["Triangles"] != null)
            {
                InOutUtils.Remove(Server.MapPath("App_Data/Results.txt"));

                LinkedList<Rectangle> rectangles = (LinkedList<Rectangle>)Session["Rectangles"];
                LinkedList<Triangle> triangles = (LinkedList<Triangle>)Session["Triangles"];

                InOutUtils.PrintToTxt<Rectangle>(Server.MapPath("App_Data/Results.txt"), rectangles, "Pradiniai staciakampiu duomenys");
                InOutUtils.PrintToTxt<Triangle>(Server.MapPath("App_Data/Results.txt"), triangles, "Pradiniai trikampiu duomenys");

                LinkedList<SelectedRectangle> selected = TaskUtils.FindRectanglesWithOneCorner(rectangles, triangles);
                LinkedList<SelectedRectangle> selected2 = TaskUtils.FindRectanglesWithTrianglesInside(rectangles, triangles);

                Session["Selected"] = selected;
                Session["Selected2"] = selected2;

                InOutUtils.WriteSelectedDataToTxt(Server.MapPath("App_Data/Results.txt"), selected, "Staciakampiai su vienu trikampio kampu viduje");
                InOutUtils.WriteSelectedData2ToTxt(Server.MapPath("App_Data/Results.txt"), selected2, "Staciakampiai su vienu trikampiu viduje");

                Rectangle biggest = TaskUtils.FindBiggestAreaRectangle(rectangles);
                Triangle biggestT = TaskUtils.FindBiggestAreaTriangle(triangles);
                bool rectangle = false;
                bool triangle = false;
                if (biggest != null && biggest.Area() != 0)
                {
                    rectangle = true;
                }
                if (biggestT != null && biggestT.Area() != 0)
                {
                    triangle = true;
                }
                double comparison = TaskUtils.AreaComparison(biggest, biggestT);
                InOutUtils.WriteAreaComparisonToTxt(comparison, Server.MapPath("App_Data/Results.txt"), rectangle, triangle);

                WriteSelectedRectangles1Data(selected, Table3, Label4);
                WriteSelectedRectangles2Data(selected2, Table4, Label5);
                WriteAreaComparison(comparison, rectangle, triangle, Label6, Label7);
            }
            else if (Session["Rectangles"] == null && Session["Triangles"] == null)
            {
                Label12.Visible = true;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;

            LinkedList<Rectangle> rectangles = (LinkedList<Rectangle>)Session["Rectangles"];
            LinkedList<Triangle> triangles = (LinkedList<Triangle>)Session["Triangles"];

            Label12.Visible = false;

            Triangle founded = TaskUtils.Find(name, triangles);

            bool contains = false;
            if(triangles != null)
            {
                contains = triangles.Contains(founded);
            }
            if (!contains)
            {
                InOutUtils.PrintToTxt<Rectangle>(Server.MapPath("App_Data/Results.txt"), rectangles, "Pradiniai staciakampiu duomenys");
                InOutUtils.PrintToTxt<Triangle>(Server.MapPath("App_Data/Results.txt"), triangles, "Pradiniai trikampiu duomenys");

                LinkedList<SelectedRectangle> selected = TaskUtils.FindRectanglesWithOneCorner(rectangles, triangles);
                LinkedList<SelectedRectangle> selected2 = TaskUtils.FindRectanglesWithTrianglesInside(rectangles, triangles);

                Session["Selected"] = selected;
                Session["Selected2"] = selected2;

                InOutUtils.WriteSelectedDataToTxt(Server.MapPath("App_Data/Results.txt"), selected, "Staciakampiai su vienu trikampio kampu viduje");
                InOutUtils.WriteSelectedData2ToTxt(Server.MapPath("App_Data/Results.txt"), selected2, "Staciakampiai su vienu trikampiu viduje");

                Rectangle biggest = TaskUtils.FindBiggestAreaRectangle(rectangles);
                Triangle biggestT = TaskUtils.FindBiggestAreaTriangle(triangles);
                bool rectangle = false;
                bool triangle = false;
                if (biggest != null && biggest.Area() != 0)
                {
                    rectangle = true;
                }
                if (biggestT != null && biggestT.Area() != 0)
                {
                    triangle = true;
                }
                double comparison = TaskUtils.AreaComparison(biggest, biggestT);
                InOutUtils.WriteAreaComparisonToTxt(comparison, Server.MapPath("App_Data/Results.txt"), rectangle, triangle);

                WriteSelectedRectangles1Data(selected, Table3, Label4);
                WriteSelectedRectangles2Data(selected2, Table4, Label5);
                WriteAreaComparison(comparison, rectangle, triangle, Label6, Label7);
                TextBox1.Text = string.Empty;
            }
            else
            {
                InOutUtils.Remove(Server.MapPath("App_Data/Results.txt"));
                triangles.Delete(founded);
                Session["Triangles"] = triangles;
                InOutUtils.PrintToTxt<Rectangle>(Server.MapPath("App_Data/Results.txt"), rectangles, "Pradiniai staciakampiu duomenys");
                InOutUtils.PrintToTxt<Triangle>(Server.MapPath("App_Data/Results.txt"), triangles, "Pradiniai trikampiu duomenys");

                Table2.Rows.Clear();
                WriteToTable<Triangle>(triangles, Table2, Label3);

                LinkedList<SelectedRectangle> selected = TaskUtils.FindRectanglesWithOneCorner(rectangles, triangles);
                LinkedList<SelectedRectangle> selected2 = TaskUtils.FindRectanglesWithTrianglesInside(rectangles, triangles);

                InOutUtils.WriteSelectedDataToTxt(Server.MapPath("App_Data/Results.txt"), selected, "Staciakampiai su vienu trikampio kampu viduje");
                InOutUtils.WriteSelectedData2ToTxt(Server.MapPath("App_Data/Results.txt"), selected2, "Staciakampiai su vienu trikampiu viduje");

                Rectangle biggest = TaskUtils.FindBiggestAreaRectangle(rectangles);
                Triangle biggestT = TaskUtils.FindBiggestAreaTriangle(triangles);
                bool rectangle = false;
                bool triangle = false;
                if (biggest != null && biggest.Area() != 0)
                {
                    rectangle = true;
                }
                if (biggestT != null && biggestT.Area() != 0)
                {
                    triangle = true;
                }
                double comparison = TaskUtils.AreaComparison(biggest, biggestT);
                InOutUtils.WriteAreaComparisonToTxt(comparison, Server.MapPath("App_Data/Results.txt"), rectangle, triangle);

                WriteSelectedRectangles1Data(selected, Table3, Label4);
                WriteSelectedRectangles2Data(selected2, Table4, Label5);
                WriteAreaComparison(comparison, rectangle, triangle, Label6, Label7);

                TextBox1.Text = string.Empty;
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            LinkedList<Rectangle> rectangles = (LinkedList<Rectangle>)Session["Rectangles"];
            LinkedList<Triangle> triangles = (LinkedList<Triangle>)Session["Triangles"];
            LinkedList<SelectedRectangle> selected = (LinkedList<SelectedRectangle>)Session["Selected"];
            LinkedList<SelectedRectangle> selected2 = (LinkedList<SelectedRectangle>)Session["Selected2"];

            if(rectangles != null)rectangles.Sort();
            if(triangles != null)triangles.Sort();
            if(selected != null)selected.Sort();
            if(selected2 != null)selected2.Sort();

            InOutUtils.Remove(Server.MapPath("App_Data/Results.txt"));
            
            Session["Rectangles"] = rectangles;
            Session["Triangles"] = triangles;
            Session["Selected"] = selected;
            Session["Selected2"] = selected2;

            InOutUtils.PrintToTxt<Rectangle>(Server.MapPath("App_Data/Results.txt"), rectangles, "Pradiniai staciakampiu duomenys");
            InOutUtils.PrintToTxt<Triangle>(Server.MapPath("App_Data/Results.txt"), triangles, "Pradiniai trikampiu duomenys");

            Table1.Rows.Clear();
            Table2.Rows.Clear();
            WriteToTable<Rectangle>(rectangles, Table1, Label2);
            WriteToTable<Triangle>(triangles, Table2, Label3);

            InOutUtils.WriteSelectedDataToTxt(Server.MapPath("App_Data/Results.txt"), selected, "Staciakampiai su vienu trikampio kampu viduje");
            InOutUtils.WriteSelectedData2ToTxt(Server.MapPath("App_Data/Results.txt"), selected2, "Staciakampiai su vienu trikampiu viduje");

            Rectangle biggest = TaskUtils.FindBiggestAreaRectangle(rectangles);
            Triangle biggestT = TaskUtils.FindBiggestAreaTriangle(triangles);
            bool rectangle = false;
            bool triangle = false;
            if (biggest != null && biggest.Area() != 0)
            {
                rectangle = true;
            }
            if (biggestT != null && biggestT.Area() != 0)
            {
                triangle = true;
            }
            double comparison = TaskUtils.AreaComparison(biggest, biggestT);
            InOutUtils.WriteAreaComparisonToTxt(comparison, Server.MapPath("App_Data/Results.txt"), rectangle, triangle);

            WriteSelectedRectangles1Data(selected, Table3, Label4);
            WriteSelectedRectangles2Data(selected2, Table4, Label5);
            WriteAreaComparison(comparison, rectangle, triangle, Label6, Label7);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            Table1.Rows.Clear();
            Table2.Rows.Clear();
            Table3.Rows.Clear();
            Table4.Rows.Clear();
            Session.Clear();
            string folderPath = Server.MapPath("~/App_Data/");
            if (System.IO.Directory.Exists(folderPath))
            {
                foreach (string file in System.IO.Directory.GetFiles(folderPath))
                {
                     System.IO.File.Delete(file);
                }
            }
            Label2.Visible = false;
            Label3.Visible = false;
            Label4.Visible = false;
            Label5.Visible = false;
            Label6.Visible = false;
            Label7.Visible = false;
            Label12.Visible = false;
            Label10.Visible = false;
            Label11.Visible = false;
        }
    }
}