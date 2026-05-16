using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace CinemaBookSystem
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMsg.Text = "请输入用户名和密码";
                return;
            }

            DataTable dt = DBHelper.ExecuteQuery(
                "SELECT * FROM Users WHERE Username=@u AND Password=@p",
                new SqlParameter("@u", username),
                new SqlParameter("@p", password));

            if (dt.Rows.Count > 0)
            {
                Session["UserId"] = dt.Rows[0]["UserId"];
                Session["Username"] = dt.Rows[0]["Username"];
                Session["Role"] = dt.Rows[0]["Role"];
                Response.Redirect("Default.aspx");
            }
            else
            {
                lblMsg.Text = "用户名或密码错误";
            }
        }
    }
}