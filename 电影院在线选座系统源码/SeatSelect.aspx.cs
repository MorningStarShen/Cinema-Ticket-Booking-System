using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

namespace CinemaBookSystem
{
    public partial class SeatSelect : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx"); return; }
            if (!IsPostBack)
            {
                string movieId = Request.QueryString["movieId"];
                BindShows(movieId);
            }
        }

        private void BindShows(string movieId)
        {
            string sql = "SELECT s.ShowId, m.MovieName + ' - ' + CONVERT(varchar,s.ShowTime,120) + ' - ' + s.Hall as ShowInfo " +
                        "FROM Shows s JOIN Movies m ON s.MovieId=m.MovieId";
            if (!string.IsNullOrEmpty(movieId))
                sql += " WHERE s.MovieId=" + movieId;
            sql += " ORDER BY s.ShowTime";

            ddlShow.DataSource = DBHelper.ExecuteQuery(sql);
            ddlShow.DataTextField = "ShowInfo";
            ddlShow.DataValueField = "ShowId";
            ddlShow.DataBind();
            ddlShow.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--请选择场次--", ""));
        }

        protected void ddlShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlShow.SelectedValue))
            {
                pnlSeats.Visible = false;
                return;
            }
            pnlSeats.Visible = true;
            LoadSeats();
        }

        private void LoadSeats()
        {
            int showId = int.Parse(ddlShow.SelectedValue);
            DataTable soldSeats = DBHelper.ExecuteQuery(
                "SELECT SeatNo FROM Orders WHERE ShowId=@id AND Status=1",
                new SqlParameter("@id", showId));

            System.Collections.Generic.List<string> sold = new System.Collections.Generic.List<string>();
            foreach (DataRow row in soldSeats.Rows)
                sold.Add(row["SeatNo"].ToString());

            StringBuilder sb = new StringBuilder();
            string[] rows = { "A", "B", "C", "D", "E" };
            ddlSeat.Items.Clear();

            foreach (string r in rows)
            {
                for (int i = 1; i <= 8; i++)
                {
                    string seatNo = r + i;
                    bool isSold = sold.Contains(seatNo);
                    string css = isSold ? "seat sold" : "seat available";
                    sb.AppendFormat("<span class='{0}'>{1}</span>", css, seatNo);
                    if (!isSold)
                        ddlSeat.Items.Add(seatNo);
                }
                sb.Append("<br/>");
            }
            litSeats.Text = sb.ToString();
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlSeat.SelectedValue))
            {
                lblMsg.Text = "请选择座位";
                return;
            }

            int showId = int.Parse(ddlShow.SelectedValue);
            string seatNo = ddlSeat.SelectedValue;
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // 检查座位是否已被预订
            object exists = DBHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE ShowId=@s AND SeatNo=@seat AND Status=1",
                new SqlParameter("@s", showId),
                new SqlParameter("@seat", seatNo));

            if (Convert.ToInt32(exists) > 0)
            {
                lblMsg.Text = "该座位已被预订";
                LoadSeats();
                return;
            }

            DBHelper.ExecuteNonQuery(
                "INSERT INTO Orders(ShowId,SeatNo,CustomerName,Phone) VALUES(@s,@seat,@n,@p)",
                new SqlParameter("@s", showId),
                new SqlParameter("@seat", seatNo),
                new SqlParameter("@n", name),
                new SqlParameter("@p", phone));

            lblMsg.Text = "订票成功！座位：" + seatNo;
            lblMsg.ForeColor = System.Drawing.Color.Green;
            LoadSeats();
            txtName.Text = "";
            txtPhone.Text = "";
        }
    }
}