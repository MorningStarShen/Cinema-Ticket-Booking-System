using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CinemaBookSystem
{
    public partial class OrderManage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx"); return; }
            if (!IsPostBack) BindData("");
        }

        private void BindData(string keyword)
        {
            string sql = @"SELECT o.*, m.MovieName, s.ShowTime, s.Hall 
                          FROM Orders o 
                          JOIN Shows s ON o.ShowId=s.ShowId 
                          JOIN Movies m ON s.MovieId=m.MovieId";
            
            if (!string.IsNullOrEmpty(keyword))
            {
                sql += " WHERE o.CustomerName LIKE @k OR o.Phone LIKE @k";
                gvOrders.DataSource = DBHelper.ExecuteQuery(sql, new SqlParameter("@k", "%" + keyword + "%"));
            }
            else
            {
                gvOrders.DataSource = DBHelper.ExecuteQuery(sql);
            }
            gvOrders.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindData(txtSearch.Text.Trim());
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CancelOrder")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                DBHelper.ExecuteNonQuery("UPDATE Orders SET Status=0 WHERE OrderId=@id", new SqlParameter("@id", id));
                BindData(txtSearch.Text.Trim());
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = DBHelper.ExecuteQuery(@"SELECT o.OrderId as 订单号, m.MovieName as 电影, 
                s.ShowTime as 场次时间, s.Hall as 影厅, o.SeatNo as 座位, 
                o.CustomerName as 姓名, o.Phone as 电话, o.OrderTime as 订单时间,
                CASE o.Status WHEN 1 THEN '已预订' ELSE '已取消' END as 状态
                FROM Orders o 
                JOIN Shows s ON o.ShowId=s.ShowId 
                JOIN Movies m ON s.MovieId=m.MovieId");

            StringBuilder sb = new StringBuilder();
            // 表头
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                if (i < dt.Columns.Count - 1) sb.Append("\t");
            }
            sb.AppendLine();
            // 数据
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sb.Append(row[i].ToString());
                    if (i < dt.Columns.Count - 1) sb.Append("\t");
                }
                sb.AppendLine();
            }

            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=Orders_" + DateTime.Now.ToString("yyyyMMdd") + ".xls");
            Response.ContentEncoding = Encoding.UTF8;
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.Write(sb.ToString());
            Response.End();
        }
    }
}