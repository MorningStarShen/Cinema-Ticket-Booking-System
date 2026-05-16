<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SeatSelect.aspx.cs" Inherits="CinemaBookSystem.SeatSelect" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>选座购票</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .nav { background: #333; padding: 10px; margin-bottom: 20px; }
        .nav a { color: white; margin-right: 20px; text-decoration: none; padding: 8px 15px; }
        .nav a:hover { background: #555; }
        .screen { background: #ccc; text-align: center; padding: 5px; margin: 20px auto; width: 400px; }
        .seats { margin: 20px auto; width: 400px; }
        .seat { width: 35px; height: 35px; margin: 3px; display: inline-block; text-align: center; line-height: 35px; cursor: pointer; border: 1px solid #ccc; }
        .seat.available { background: #4CAF50; color: white; }
        .seat.sold { background: #f44336; color: white; cursor: not-allowed; }
        .seat.selected { background: #2196F3; color: white; }
        .form-group { margin: 10px 0; }
        .form-group label { display: inline-block; width: 80px; }
        .btn { padding: 10px 20px; cursor: pointer; }
        .btn-primary { background: #4CAF50; color: white; border: none; }
        .legend { margin: 10px 0; }
        .legend span { margin-right: 15px; padding: 3px 8px; }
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
        <h2>选座购票</h2>
        <div class="form-group">
            <label>选择场次:</label>
            <asp:DropDownList ID="ddlShow" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlShow_SelectedIndexChanged" />
        </div>
        <asp:Panel ID="pnlSeats" runat="server" Visible="false">
            <div class="screen">银 幕</div>
            <div class="legend">
                <span class="seat available">可选</span>
                <span class="seat sold">已售</span>
                <span class="seat selected">已选</span>
            </div>
            <div class="seats">
                <asp:Literal ID="litSeats" runat="server" />
            </div>
            <hr />
            <h3>订票信息</h3>
            <div class="form-group">
                <label>选择座位:</label>
                <asp:DropDownList ID="ddlSeat" runat="server" />
            </div>
            <div class="form-group">
                <label>姓名:</label>
                <asp:TextBox ID="txtName" runat="server" />
            </div>
            <div class="form-group">
                <label>电话:</label>
                <asp:TextBox ID="txtPhone" runat="server" />
            </div>
            <asp:Button ID="btnBook" runat="server" Text="确认订票" CssClass="btn btn-primary" OnClick="btnBook_Click" />
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
        </asp:Panel>
    </form>
</body>
</html>