using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CinemaBookSystem
{
    public partial class MovieManage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx"); return; }
            if (!IsPostBack) BindData();
        }

        private void BindData()
        {
            gvMovies.DataSource = DBHelper.ExecuteQuery("SELECT * FROM Movies");
            gvMovies.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int duration = int.Parse(txtDuration.Text);
            decimal price = decimal.Parse(txtPrice.Text);

            if (string.IsNullOrEmpty(hfMovieId.Value))
            {
                DBHelper.ExecuteNonQuery("INSERT INTO Movies(MovieName,Duration,Price) VALUES(@n,@d,@p)",
                    new SqlParameter("@n", name),
                    new SqlParameter("@d", duration),
                    new SqlParameter("@p", price));
            }
            else
            {
                DBHelper.ExecuteNonQuery("UPDATE Movies SET MovieName=@n,Duration=@d,Price=@p WHERE MovieId=@id",
                    new SqlParameter("@n", name),
                    new SqlParameter("@d", duration),
                    new SqlParameter("@p", price),
                    new SqlParameter("@id", hfMovieId.Value));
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
            hfMovieId.Value = "";
            txtName.Text = "";
            txtDuration.Text = "";
            txtPrice.Text = "";
        }

        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());
            if (e.CommandName == "EditMovie")
            {
                DataTable dt = DBHelper.ExecuteQuery("SELECT * FROM Movies WHERE MovieId=@id", new SqlParameter("@id", id));
                if (dt.Rows.Count > 0)
                {
                    hfMovieId.Value = id.ToString();
                    txtName.Text = dt.Rows[0]["MovieName"].ToString();
                    txtDuration.Text = dt.Rows[0]["Duration"].ToString();
                    txtPrice.Text = dt.Rows[0]["Price"].ToString();
                }
            }
            else if (e.CommandName == "DeleteMovie")
            {
                DBHelper.ExecuteNonQuery("DELETE FROM Movies WHERE MovieId=@id", new SqlParameter("@id", id));
                BindData();
            }
        }
    }
}