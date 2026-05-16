using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CinemaBookSystem
{
    public partial class ShowManage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx"); return; }
            if (!IsPostBack)
            {
                BindMovies();
                BindData();
            }
        }

        private void BindMovies()
        {
            ddlMovie.DataSource = DBHelper.ExecuteQuery("SELECT MovieId,MovieName FROM Movies");
            ddlMovie.DataTextField = "MovieName";
            ddlMovie.DataValueField = "MovieId";
            ddlMovie.DataBind();
        }

        private void BindData()
        {
            gvShows.DataSource = DBHelper.ExecuteQuery(
                "SELECT s.*,m.MovieName FROM Shows s JOIN Movies m ON s.MovieId=m.MovieId ORDER BY ShowTime");
            gvShows.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int movieId = int.Parse(ddlMovie.SelectedValue);
            DateTime showTime = DateTime.Parse(txtShowTime.Text);
            string hall = txtHall.Text.Trim();

            if (string.IsNullOrEmpty(hfShowId.Value))
            {
                DBHelper.ExecuteNonQuery("INSERT INTO Shows(MovieId,ShowTime,Hall) VALUES(@m,@t,@h)",
                    new SqlParameter("@m", movieId),
                    new SqlParameter("@t", showTime),
                    new SqlParameter("@h", hall));
            }
            else
            {
                DBHelper.ExecuteNonQuery("UPDATE Shows SET MovieId=@m,ShowTime=@t,Hall=@h WHERE ShowId=@id",
                    new SqlParameter("@m", movieId),
                    new SqlParameter("@t", showTime),
                    new SqlParameter("@h", hall),
                    new SqlParameter("@id", hfShowId.Value));
            }
            ClearForm();
            BindData();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfShowId.Value = "";
            txtShowTime.Text = "";
            txtHall.Text = "";
        }

        protected void gvShows_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());
            if (e.CommandName == "EditShow")
            {
                DataTable dt = DBHelper.ExecuteQuery("SELECT * FROM Shows WHERE ShowId=@id", new SqlParameter("@id", id));
                if (dt.Rows.Count > 0)
                {
                    hfShowId.Value = id.ToString();
                    ddlMovie.SelectedValue = dt.Rows[0]["MovieId"].ToString();
                    txtShowTime.Text = Convert.ToDateTime(dt.Rows[0]["ShowTime"]).ToString("yyyy-MM-ddTHH:mm");
                    txtHall.Text = dt.Rows[0]["Hall"].ToString();
                }
            }
            else if (e.CommandName == "DeleteShow")
            {
                DBHelper.ExecuteNonQuery("DELETE FROM Shows WHERE ShowId=@id", new SqlParameter("@id", id));
                BindData();
            }
        }
    }
}