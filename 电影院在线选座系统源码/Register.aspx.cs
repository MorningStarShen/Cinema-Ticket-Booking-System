using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace CinemaBookSystem
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string password2 = txtPassword2.Text;
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMsg.Text = "用户名和密码不能为空";
                return;
            }

            if (password != password2)
            {
                lblMsg.Text = "两次密码输入不一致";
                return;
            }

            // 检查用户名是否存在
            object exists = DBHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username=@u",
                new SqlParameter("@u", username));

            if (Convert.ToInt32(exists) > 0)
            {
                lblMsg.Text = "用户名已存在";
                return;
            }

            // 注册用户
            DBHelper.ExecuteNonQuery(
                "INSERT INTO Users(Username,Password,Phone,Role) VALUES(@u,@p,@ph,0)",
                new SqlParameter("@u", username),
                new SqlParameter("@p", password),
                new SqlParameter("@ph", phone));

            lblMsg.Text = "注册成功！即将跳转登录...";
            lblMsg.CssClass = "msg msg-success";
            ClientScript.RegisterStartupScript(this.GetType(), "redirect", 
                "setTimeout(function(){window.location='Login.aspx';},1500);", true);
        }
    }
}