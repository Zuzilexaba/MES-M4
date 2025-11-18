using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MES_M4
{
    public partial class Payment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridView1.SelectedIndex = -1;
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.SelectedRow;
            string quotationId = row.Cells[1].Text;
            decimal totalAmount = 0;

            if (decimal.TryParse(row.Cells[9].Text, out totalAmount))
            {
                txtTotalAmount.Text = totalAmount.ToString("0.00");
            }

            SqlDataSource2.SelectParameters["id"].DefaultValue = quotationId;

            DataView dv = (DataView)SqlDataSource2.Select(DataSourceSelectArguments.Empty);

            if (dv != null && dv.Count > 0)
            {
                decimal amountPaid = Convert.ToDecimal(dv[0]["amountPaid"]);
                txtAmountPaid.Text = amountPaid.ToString("0.00");

                // Calculate amount due
                decimal amountDue = totalAmount - amountPaid;
                txtAmountDue.Text = amountDue.ToString("0.00");
            }
            else
            {
                txtAmountPaid.Text = "0.00";
                txtAmountDue.Text = totalAmount.ToString("0.00");
            }


            //// --- Get Payment Date ---
            SqlDataSource3.SelectParameters["id"].DefaultValue = quotationId;
            DataView dv3 = (DataView)SqlDataSource3.Select(DataSourceSelectArguments.Empty);

            if (dv3 != null && dv3.Count > 0 && dv3[0][0] != DBNull.Value)
            {
                DateTime paymentDate = Convert.ToDateTime(dv3[0][0]);
                txtPaymentDate.Text = paymentDate.ToShortDateString();
            }
            else
            {
                txtPaymentDate.Text = "No payment yet";
            }
        }


        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GridView1.SelectedIndex = -1;
            GridView1.DataBind();

            txtAmountPaid.Text = "";
            txtAmountDue.Text = "";
            txtPaymentDate.Text = "";
            txtTotalAmount.Text = "";
        }
    }
}