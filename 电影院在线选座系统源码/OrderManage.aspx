<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderManage.aspx.cs" Inherits="CinemaBookSystem.OrderManage" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>订单管理</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .nav { background: #333; padding: 10px; margin-bottom: 20px; }
        .nav a { color: white; margin-right: 20px; text-decoration: none; padding: 8px 15px; }
        .nav a:hover { background: #555; }
        table { border-collapse: collapse; width: 100%; margin-top: 10px; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background: #4CAF50; color: white; }
        tr:nth-child(even) { background: #f2f2f2; }
        .btn { padding: 8px 15px; margin: 5px; cursor: pointer; }
        .btn-primary { background: #4CAF50; color: white; border: none; }
        .btn-info { background: #2196F3; color: white; border: none; }
        .search-box { margin-bottom: 15px; }
        .search-box input { padding: 5px; width: 200px; }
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
        <h2>订单管理</h2>
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="输入姓名或电话搜索" />
            <asp:Button ID="btnSearch" runat="server" Text="搜索" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnExport" runat="server" Text="导出Excel" CssClass="btn btn-info" OnClick="btnExport_Click" />
        </div>
        <asp:GridView ID="gvOrders" runat="server" AutoGenerateColumns="False" DataKeyNames="OrderId" OnRowCommand="gvOrders_RowCommand">
            <Columns>
                <asp:BoundField DataField="OrderId" HeaderText="订单号" />
                <asp:BoundField DataField="MovieName" HeaderText="电影" />
                <asp:BoundField DataField="ShowTime" HeaderText="场次" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:BoundField DataField="Hall" HeaderText="影厅" />
                <asp:BoundField DataField="SeatNo" HeaderText="座位" />
                <asp:BoundField DataField="CustomerName" HeaderText="姓名" />
                <asp:BoundField DataField="Phone" HeaderText="电话" />
                <asp:BoundField DataField="OrderTime" HeaderText="订单时间" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:TemplateField HeaderText="状态">
                    <ItemTemplate>
                        <%# Convert.ToInt32(Eval("Status")) == 1 ? "已预订" : "已取消" %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="操作">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="CancelOrder" CommandArgument='<%# Eval("OrderId") %>' 
                            Text="取消" OnClientClick="return confirm('确定取消订单?');" 
                            Visible='<%# Convert.ToInt32(Eval("Status")) == 1 %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>