<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CinemaBookSystem.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>登录 - 电影院选座系统</title>
    <style>
        body { font-family: Arial; background: #f5f5f5; }
        .login-box { width: 350px; margin: 100px auto; background: white; padding: 30px; border-radius: 5px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
        h2 { text-align: center; color: #333; margin-bottom: 25px; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: block; margin-bottom: 5px; color: #666; }
        .form-group input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 3px; box-sizing: border-box; }
        .btn { width: 100%; padding: 12px; border: none; border-radius: 3px; cursor: pointer; font-size: 14px; }
        .btn-primary { background: #4CAF50; color: white; }
        .btn-primary:hover { background: #45a049; }
        .links { text-align: center; margin-top: 15px; }
        .links a { color: #2196F3; text-decoration: none; }
        .msg { color: red; text-align: center; margin-bottom: 10px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-box">
            <h2>用户登录</h2>
            <asp:Label ID="lblMsg" runat="server" CssClass="msg" />
            <div class="form-group">
                <label>用户名</label>
                <asp:TextBox ID="txtUsername" runat="server" />
            </div>
            <div class="form-group">
                <label>密码</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
            </div>
            <asp:Button ID="btnLogin" runat="server" Text="登 录" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
            <div class="links">
                <a href="Register.aspx">没有账号？立即注册</a>
            </div>
        </div>
    </form>
</body>
</html>