<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieManage.aspx.cs" Inherits="CinemaBookSystem.MovieManage" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>电影管理</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .nav { background: #333; padding: 10px; margin-bottom: 20px; }
        .nav a { color: white; margin-right: 20px; text-decoration: none; padding: 8px 15px; }
        .nav a:hover { background: #555; }
        table { border-collapse: collapse; width: 100%; margin-top: 10px; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background: #4CAF50; color: white; }
        tr:nth-child(even) { background: #f2f2f2; }
        .form-group { margin: 10px 0; }
        .form-group label { display: inline-block; width: 80px; }
        .form-group input { padding: 5px; width: 200px; }
        .btn { padding: 8px 15px; margin: 5px; cursor: pointer; }
        .btn-primary { background: #4CAF50; color: white; border: none; }
        .btn-danger { background: #f44336; color: white; border: none; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="nav">
            <a href="Default.aspx">首页</a>
            <a href="MovieManage.aspx">电影管理</a>
            <a href="ShowManage.aspx">场次管理</a>
            <a href="OrderManage.aspx">订单管理</a>
        </div>
        <h2>电影管理</h2>
        <div style="background:#f9f9f9; padding:15px; margin-bottom:20px;">
            <asp:HiddenField ID="hfMovieId" runat="server" />
            <div class="form-group">
                <label>电影名称:</label>
                <asp:TextBox ID="txtName" runat="server" />
            </div>
            <div class="form-group">
                <label>时长(分钟):</label>
                <asp:TextBox ID="txtDuration" runat="server" />
            </div>
            <div class="form-group">
                <label>票价:</label>
                <asp:TextBox ID="txtPrice" runat="server" />
            </div>
            <asp:Button ID="btnSave" runat="server" Text="保存" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnClear" runat="server" Text="清空" CssClass="btn" OnClick="btnClear_Click" />
        </div>
        <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" DataKeyNames="MovieId" OnRowCommand="gvMovies_RowCommand">
            <Columns>
                <asp:BoundField DataField="MovieId" HeaderText="ID" />
                <asp:BoundField DataField="MovieName" HeaderText="电影名称" />
                <asp:BoundField DataField="Duration" HeaderText="时长(分钟)" />
                <asp:BoundField DataField="Price" HeaderText="票价" DataFormatString="{0:F2}" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="EditMovie" CommandArgument='<%# Eval("MovieId") %>' Text="编辑" />
                        <asp:LinkButton runat="server" CommandName="DeleteMovie" CommandArgument='<%# Eval("MovieId") %>' Text="删除" OnClientClick="return confirm('确定删除?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>