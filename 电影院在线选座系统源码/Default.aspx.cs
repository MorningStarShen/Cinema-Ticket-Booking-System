using System;
using System.Web.UI;

namespace CinemaBookSystem
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                gvMovies.DataSource = DBHelper.ExecuteQuery("SELECT * FROM Movies");
                gvMovies.DataBind();
            }
            
            lblUser.Text = "欢迎, " + Session["Username"].ToString() + " | ";
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}