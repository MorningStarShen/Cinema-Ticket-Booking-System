<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CinemaBookSystem.Default" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>电影院在线选座系统</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .nav { background: #333; padding: 10px; margin-bottom: 20px; }
        .nav a { color: white; margin-right: 20px; text-decoration: none; padding: 8px 15px; }
        .nav a:hover { background: #555; }
        h2 { color: #333; }
        table { border-collapse: collapse; width: 100%; margin-top: 10px; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background: #4CAF50; color: white; }
        tr:nth-child(even) { background: #f2f2f2; }
        .btn { padding: 5px 10px; margin: 2px; cursor: pointer; }
        .btn-primary { background: #4CAF50; color: white; border: none; }
        .btn-danger { background: #f44336; color: white; border: none; }
        .btn-info { background: #2196F3; color: white; border: none; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="nav">
            <a href="Default.aspx">首页</a>
            <a href="MovieManage.aspx">电影管理</a>
            <a href="ShowManage.aspx">场次管理</a>
            <a href="OrderManage.aspx">订单管理</a>
            <span style="float:right;">
                <asp:Label ID="lblUser" runat="server" />
                <asp:LinkButton ID="lnkLogout" runat="server" Text="退出" OnClick="lnkLogout_Click" style="color:white;" />
            </span>
        </div>
        <h2>欢迎使用电影院在线选座系统</h2>
        <h3>今日热映</h3>
        <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" CssClass="table">
            <Columns>
                <asp:BoundField DataField="MovieName" HeaderText="电影名称" />
                <asp:BoundField DataField="Duration" HeaderText="时长(分钟)" />
                <asp:BoundField DataField="Price" HeaderText="票价" DataFormatString="{0:C}" />
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" NavigateUrl='<%# "SeatSelect.aspx?movieId=" + Eval("MovieId") %>' Text="选座购票" CssClass="btn btn-primary" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>