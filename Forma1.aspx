<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Forma1.aspx.cs" Inherits="Lab3.Forma1" MaintainScrollPositionOnPostBack ="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Laboratorinis 3</title>
    <style>
        body {
            background:rgba(0,0,0,0.1);
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
        }
        h1, h3{
            font-size:20px;
        }
        virsus {
            position: fixed;
            background: white;
            width: 80%;
            border-radius: 0 0 15px 15px;
            top: 0;
            left: 50%;
            transform: translateX(-50%);
            height: 80px;
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 20px;
            border: 1px solid #ccc;
            z-index: 1000;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .HeaderLabel {
            font-weight: bold;
            margin-right: 20px;
        }
        .Button {
            width: 200px;
            padding: 5px 15px;
            height: 35px;
            border-radius: 20px;
            cursor: pointer;
            border:1px solid white;
            background: #4A90E2;
            transition: 0.2s;
            color:white;
        }
        .Button:hover {
            background: rgb(179, 181, 234);
            transform:translateY(-4px);
        }
        .main-content {
            display: flex;
            flex-wrap: wrap; 
            justify-content: center;
            gap: 20px;
            margin: 100px auto 40px auto;
            width: 90%;
            max-width: 1700px;
        }
        .left-block, .right-block {
            background: white;
            padding: 20px;
            flex: 1; 
            min-width: 400px;
            border-radius: 10px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            min-height: 300px;
        }
        .results-block {
            background: white;
            padding: 20px;
            flex: 1 1 100%; 
            border-radius: 10px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            margin-top: 10px;
        }
        table {
            width: 100%;
            border-collapse:collapse;
            margin: 15px 0;
            font-size: 14px;
            background-color: white;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.05);
            border: 1px solid black;

        }
        table th {
            background-color: #4A90E2; 
            color:white;
            font-weight: bold;
            text-align: left;
            padding: 12px 15px;
        }
        table td {
            padding: 10px 15px;
            border-bottom: 1px solid #eeeeee;
            color: #333;
        }
        tr :hover {
            background-color: #4A90E2;
            color:white;
            transition:0.2s;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        
        <virsus>
            <asp:Label ID="Label1" runat="server" CssClass="HeaderLabel" Text="Laboratorinis darbas nr.3"></asp:Label>
            <asp:Button ID="Button3" CssClass="Button" runat="server" OnClick="Button3_Click" Text="Skaiciuoti" />
            <asp:Button ID="Button5" CssClass="Button" runat="server" OnClick="Button5_Click" Text="Rikiuoti duomenis" />
            <asp:Button ID="Button6" CssClass="Button" runat="server" OnClick="Button6_Click" Text="Istrinti visus duomenis" />
        </virsus>

        <div class="main-content">
            
            <div class="left-block">
                <h1>
                        <asp:Label ID="Label13" runat="server" Text="Staciakampiu duomenys"></asp:Label>
                </h1>
                    
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <asp:Label ID="Label10" runat="server" Visible="False" ForeColor="Red"></asp:Label>
                <br /><br />
                <asp:Button ID="Button1" class="Button" runat="server" OnClick="Button1_Click" Text="Ikelti staciakampiu duomenis" />
                <br /><br />
                <asp:Label ID="Label2" runat="server" Text="Pradiniai staciakampiu duomenys" Visible="False" Font-Bold="True"></asp:Label>
                <asp:Table ID="Table1" runat="server" GridLines="Both" Visible="False"></asp:Table>
            </div>

            <div class="right-block">
                <h3>

                    <asp:Label ID="Label14" runat="server" Text="Trikampiu duomenys"></asp:Label>

                </h3>
                <asp:FileUpload ID="FileUpload2" runat="server" />
                <asp:Label ID="Label11" runat="server" Visible="False" ForeColor="Red"></asp:Label>
                <br /><br />
                <asp:Button ID="Button2" class="Button" runat="server" OnClick="Button2_Click" Text="Ikelti trikampiu duomenis" />
                <br /><br />
                <asp:Label ID="Label3" runat="server" Text="Pradiniai trikampiu duomenys" Visible="False" Font-Bold="true"></asp:Label>
                <asp:Table ID="Table2" runat="server" GridLines="Both" Visible="False"></asp:Table>
            </div>

            <div class="results-block">
                <h3>

                    <asp:Label ID="Label15" runat="server" Text="Skaiciavimu rezultatai"></asp:Label>

                </h3>
                
                <asp:Label ID="Label12" runat="server" ForeColor="Red" Text="Nera duomenu" Visible="False"></asp:Label>
                
                <asp:Label ID="Label4" runat="server" Text="Staciakampiai su vienu trikampio kampu viduje" Visible="False" Font-Bold="true"></asp:Label>
                <asp:Table ID="Table3" runat="server" GridLines="Both" Visible="False"></asp:Table>
                
                <br />
                <asp:Label ID="Label5" runat="server" Text="Staciakampiai kuriu viduje yra vienas trikampis" Visible="False" Font-Bold="true"></asp:Label>
                <asp:Table ID="Table4" runat="server" GridLines="Both" Visible="False"></asp:Table>
                
                <br />
                <asp:Label ID="Label6" runat="server" Text="Plotu palyginimas" Visible="False"></asp:Label>
                <asp:Label ID="Label7" runat="server" Text="" Visible="False"></asp:Label>
                
                <br /><br />
                <div style="border-top: 1px solid #eee; padding-top: 20px;">
                    <asp:TextBox ID="TextBox1" runat="server" Width="300px" placeholder="Įveskite trikampio,kuri norit istrinti, varda..."></asp:TextBox>
                    <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Istrinti" CssClass="Button" />
                </div>
                
            </div>

        </div>
    </form>
</body>
</html>