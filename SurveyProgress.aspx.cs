using System;
using System.Data.SqlClient;
using System.Configuration;

namespace MES_M4
{
    public partial class SurveyProgress : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string quotationID = GridView1.SelectedDataKey.Value.ToString();
            ShowSurveyStatus(quotationID);
        }

        private void ShowSurveyStatus(string quotationID)
        {
            string status = null;
            string connString = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"SELECT progress_status FROM Quotation WHERE quotation_id = @quotation_id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@quotation_id", quotationID);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    status = result.ToString();
            }

            // Hide if nothing found
            //statusSection.Visible = !string.IsNullOrEmpty(status);
            statusSection.Visible = true;
            ResetStatusCircles();

            if (string.IsNullOrEmpty(status))
                return;

            switch (status)
            {
                case "Pending":
                    stepPending.Attributes["class"] = "status-circle status-active";
                    break;
                case "Reviewed":
                    stepPending.Attributes["class"] = "status-circle status-active";
                    stepReviewed.Attributes["class"] = "status-circle status-active";
                    break;
                case "Approved":
                    stepPending.Attributes["class"] = "status-circle status-active";
                    stepReviewed.Attributes["class"] = "status-circle status-active";
                    stepApproved.Attributes["class"] = "status-circle status-active";
                    break;
                case "In Progress":
                    stepPending.Attributes["class"] = "status-circle status-active";
                    stepReviewed.Attributes["class"] = "status-circle status-active";
                    stepApproved.Attributes["class"] = "status-circle status-active";
                    stepInProgress.Attributes["class"] = "status-circle status-active";
                    break;
                case "Completed":
                    stepPending.Attributes["class"] = "status-circle status-active";
                    stepReviewed.Attributes["class"] = "status-circle status-active";
                    stepApproved.Attributes["class"] = "status-circle status-active";
                    stepInProgress.Attributes["class"] = "status-circle status-active";
                    stepCompleted.Attributes["class"] = "status-circle status-active";
                    break;
            }
        }

        private void ResetStatusCircles()
        {
            stepPending.Attributes["class"] = "status-circle";
            stepReviewed.Attributes["class"] = "status-circle";
            stepApproved.Attributes["class"] = "status-circle";
            stepInProgress.Attributes["class"] = "status-circle";
            stepCompleted.Attributes["class"] = "status-circle";
        }

        protected void backBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("LoggedInViewer.aspx");
        }
    }
}
