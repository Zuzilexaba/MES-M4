using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MES_M4
{
    public partial class Surveys : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropDowns();
                int customerID = 29;
                LoadQuotations(customerID);
            }
        }
        private void LoadQuotations(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                                SELECT 
                                    q.quotation_id,
                                    s.name,
                                    s.streetNumber,
                                    s.streetName,
                                    s.suburb,
                                    s.city,
                                    s.province,
                                    s.postalCode,
                                    st.typename,
                                    q.estimated_start_date,
                                    q.estimated_end_date,
                                    q.total_amount,
                                    q.progress_status
                                FROM Quotation q
                                LEFT JOIN Site s ON q.quotation_id = s.quotation_id
                                LEFT JOIN Site_Survey ss ON s.site_id = ss.site_id
                                LEFT JOIN Survey_Type st ON ss.surveyType_id = st.surveyType_id
                                WHERE q.customer_id = @id
                                ORDER BY q.quotation_id, s.name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    ShowQuotations.DataSource = null;
                    ShowQuotations.DataBind();
                    lblNoResults.Text = "No quotations found for this customer.";
                    lblNoResults.Visible = true;
                    return;
                }
                else
                {
                    lblNoResults.Visible = false;
                }


                var grouped = dt.AsEnumerable()
                    .GroupBy(r => new
                    {
                        QuotationID = r["quotation_id"],
                        SiteName = r["name"] != DBNull.Value ? r["name"].ToString() : "No Site Assigned",
                        StreetNumber = r["streetNumber"] != DBNull.Value ? r["streetNumber"].ToString() : "",
                        StreetName = r["streetName"] != DBNull.Value ? r["streetName"].ToString() : "",
                        Suburb = r["suburb"] != DBNull.Value ? r["suburb"].ToString() : "",
                        City = r["city"] != DBNull.Value ? r["city"].ToString() : "",
                        Province = r["province"] != DBNull.Value ? r["province"].ToString() : "",
                        PostalCode = r["postalCode"] != DBNull.Value ? r["postalCode"].ToString() : "",
                        EstimatedStart = r["estimated_start_date"] != DBNull.Value ? ((DateTime)r["estimated_start_date"]).ToString("yyyy-MM-dd") : "",
                        EstimatedEnd = r["estimated_end_date"] != DBNull.Value ? ((DateTime)r["estimated_end_date"]).ToString("yyyy-MM-dd") : "",
                        TotalAmount = r["total_amount"],
                        Status = r["progress_status"]
                    })
                    .Select(g => new
                    {
                        quotation_id = g.Key.QuotationID,
                        name = g.Key.SiteName,
                        streetNumber = g.Key.StreetNumber,
                        streetName = g.Key.StreetName,
                        suburb = g.Key.Suburb,
                        city = g.Key.City,
                        province = g.Key.Province,
                        postalCode = g.Key.PostalCode,
                        typename = string.Join(", ", g.Select(x => x["typename"] != DBNull.Value ? x["typename"].ToString() : "")),
                        estimated_start_date = g.Key.EstimatedStart,
                        estimated_end_date = g.Key.EstimatedEnd,
                        total_amount = g.Key.TotalAmount,
                        progress_status = g.Key.Status
                    }).ToList();

                ShowQuotations.DataSource = grouped;
                ShowQuotations.DataBind();
            }
        }

        private void LoadFilteredQuotations(int customerId, string quotationId, string site, string surveyType, string status, string location)
        {
            var sb = new StringBuilder();
            sb.AppendLine(@"
                SELECT 
                    q.quotation_id,
                    s.name,
                    s.streetNumber,
                    s.streetName,
                    s.suburb,
                    s.city,
                    s.province,
                    s.postalCode,
                    st.typename,
                    q.estimated_start_date,
                    q.estimated_end_date,
                    q.total_amount,
                    q.progress_status
                FROM Quotation q
                LEFT JOIN Site s ON q.quotation_id = s.quotation_id
                LEFT JOIN Site_Survey ss ON s.site_id = ss.site_id
                LEFT JOIN Survey_Type st ON ss.surveyType_id = st.surveyType_id
                WHERE q.customer_id = @CustomerID
            ");

            // Add filters only when values provided (trimmed)
            if (!string.IsNullOrWhiteSpace(quotationId))
                sb.AppendLine(" AND q.quotation_id LIKE '%' + @QuotationID + '%'");

            if (!string.IsNullOrWhiteSpace(site))
                sb.AppendLine(" AND s.name LIKE '%' + @Site + '%'");

            if (!string.IsNullOrWhiteSpace(surveyType))
                sb.AppendLine(" AND st.typename LIKE '%' + @SurveyType + '%'");

            if (!string.IsNullOrWhiteSpace(status))
                sb.AppendLine(" AND q.progress_status = @Status");

            if (!string.IsNullOrWhiteSpace(location))
            {
                sb.AppendLine(@"
                    AND (
                        ISNULL(s.streetNumber,'') LIKE '%' + @Location + '%' OR
                        ISNULL(s.streetName,'') LIKE '%' + @Location + '%' OR
                        ISNULL(s.suburb,'') LIKE '%' + @Location + '%' OR
                        ISNULL(s.city,'') LIKE '%' + @Location + '%' OR
                        ISNULL(s.province,'') LIKE '%' + @Location + '%' OR
                        ISNULL(s.postalCode,'') LIKE '%' + @Location + '%'
                    )
                ");
            }

            sb.AppendLine(" ORDER BY q.quotation_id, s.name");

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connString"].ToString()))
            using (SqlCommand cmd = new SqlCommand(sb.ToString(), conn))
            {
                // Explicit parameter types and sizes
                cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
                if (!string.IsNullOrWhiteSpace(quotationId))
                    cmd.Parameters.Add("@QuotationID", SqlDbType.NVarChar, 100).Value = quotationId.Trim();
                if (!string.IsNullOrWhiteSpace(site))
                    cmd.Parameters.Add("@Site", SqlDbType.NVarChar, 200).Value = site.Trim();
                if (!string.IsNullOrWhiteSpace(surveyType))
                    cmd.Parameters.Add("@SurveyType", SqlDbType.NVarChar, 200).Value = surveyType.Trim();
                if (!string.IsNullOrWhiteSpace(status))
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = status.Trim();
                if (!string.IsNullOrWhiteSpace(location))
                    cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 200).Value = location.Trim();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    try
                    {
                        conn.Open();
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        // Log or surface the exception during debugging
                        // e.g. System.Diagnostics.Debug.WriteLine(ex.ToString());
                        ShowQuotations.DataSource = null;
                        ShowQuotations.DataBind();
                        return;
                    }
                }
            }

            // If the result is empty, bind empty table and return
            if (dt.Rows.Count == 0)
            {
                ShowQuotations.DataSource = null;
                ShowQuotations.DataBind();
                lblNoResults.Text = "No quotations match your filter criteria.";
                lblNoResults.Visible = true;
                return;
            }
            else
            {
                lblNoResults.Visible = false;
            }

            // Group rows in-memory: aggregate typename (survey types) for the same quotation+site
            var grouped = dt.AsEnumerable()
                        .GroupBy(r => new
                        {
                            QuotationID = r["quotation_id"]?.ToString(), // convert safely to string
                            SiteName = r["name"] as string ?? "No Site Assigned",
                            StreetNumber = r["streetNumber"]?.ToString() ?? "",
                            StreetName = r["streetName"]?.ToString() ?? "",
                            Suburb = r["suburb"]?.ToString() ?? "",
                            City = r["city"]?.ToString() ?? "",
                            Province = r["province"]?.ToString() ?? "",
                            PostalCode = r["postalCode"]?.ToString() ?? "",
                            EstimatedStart = r["estimated_start_date"] == DBNull.Value ? "" :
                                         (r["estimated_start_date"] is DateTime start
                                            ? start.ToString("yyyy-MM-dd")
                                            : r["estimated_start_date"].ToString()),
                            EstimatedEnd = r["estimated_end_date"] == DBNull.Value ? "" :
                                       (r["estimated_end_date"] is DateTime end
                                            ? end.ToString("yyyy-MM-dd")
                                            : r["estimated_end_date"].ToString()),
                            TotalAmount = r["total_amount"]?.ToString(), // always string to avoid casting errors
                            Status = r["progress_status"]?.ToString()
                        })
                        .Select(g => new
                        {
                            quotation_id = g.Key.QuotationID,
                            name = g.Key.SiteName,
                            streetNumber = g.Key.StreetNumber,
                            streetName = g.Key.StreetName,
                            suburb = g.Key.Suburb,
                            city = g.Key.City,
                            province = g.Key.Province,
                            postalCode = g.Key.PostalCode,
                            typename = string.Join(", ", g
                            .Select(x => x["typename"]?.ToString())
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Distinct()),
                            estimated_start_date = g.Key.EstimatedStart,
                            estimated_end_date = g.Key.EstimatedEnd,
                            total_amount = g.Key.TotalAmount,
                            progress_status = g.Key.Status
                        })
                        .ToList();


            ShowQuotations.DataSource = grouped;
            ShowQuotations.DataBind();
        }


        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            // Replace with actual session/login id retrieval
            int customerId = 29;

            string quotationId = txtQuotationID.Text.Trim();
            string site = ddlSite.SelectedValue ?? string.Empty;
            string surveyType = ddlSurveyType.SelectedValue ?? string.Empty;
            string status = ddlStatus.SelectedValue ?? string.Empty;
            string location = txtLocation.Text.Trim();

            LoadFilteredQuotations(customerId, quotationId, site, surveyType, status, location);
        }


        protected void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtQuotationID.Text = string.Empty;
            txtLocation.Text = string.Empty;

            // Your "All" items were inserted with value "", so set SelectedValue to ""
            ddlSite.SelectedValue = "";
            ddlSurveyType.SelectedValue = "";
            ddlStatus.SelectedValue = "";

            // Re-load default quotation list for current customer
            int customerId = 29; // replace with session user id
            LoadQuotations(customerId);
        }


        private void BindDropDowns()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Sites
                SqlDataAdapter daSites = new SqlDataAdapter("SELECT DISTINCT name FROM Site ORDER BY name", con);
                DataTable dtSites = new DataTable();
                daSites.Fill(dtSites);
                ddlSite.DataSource = dtSites;
                ddlSite.DataTextField = "name";
                ddlSite.DataValueField = "name";
                ddlSite.DataBind();
                ddlSite.Items.Insert(0, new ListItem("All", ""));

                // Survey Types
                SqlDataAdapter daSurvey = new SqlDataAdapter("SELECT DISTINCT typename FROM Survey_Type ORDER BY typename", con);
                DataTable dtSurvey = new DataTable();
                daSurvey.Fill(dtSurvey);
                ddlSurveyType.DataSource = dtSurvey;
                ddlSurveyType.DataTextField = "typename";
                ddlSurveyType.DataValueField = "typename";
                ddlSurveyType.DataBind();
                ddlSurveyType.Items.Insert(0, new ListItem("All", ""));

                // Status dropdown can stay static
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", ""));
                ddlStatus.Items.Add(new ListItem("Pending", "Pending"));
                ddlStatus.Items.Add(new ListItem("Completed", "Completed"));
                ddlStatus.Items.Add(new ListItem("In Progress", "In Progress"));
            }
        }

        protected void ShowQuotations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            ShowQuotations.PageIndex = e.NewPageIndex;

            // Reapply current filters
            int customerId = 29; // or get from session/login
            string quotationId = txtQuotationID.Text.Trim();
            string site = ddlSite.SelectedValue;
            string surveyType = ddlSurveyType.SelectedValue;
            string status = ddlStatus.SelectedValue;
            string location = txtLocation.Text.Trim();

            LoadFilteredQuotations(customerId, quotationId, site, surveyType, status, location);
        }

        protected void Back_Click(object sender, EventArgs e)
        {
            Response.Redirect("LoggedInViewer.aspx");
        }
    }
}