
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;

namespace surveyManagement
{
    public partial class RequestSurvey : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string emailAddress = Session["Email"]?.ToString();
                if (emailAddress == null)
                {
                    Response.Redirect("Login.aspx");
                    return;
                }

                LoadCustomerData(emailAddress);
                LoadSites(emailAddress);

                // Check if we're coming back from updating a site
                string updatedSiteId = Request.QueryString["updated_site_id"];
                if (!string.IsNullOrEmpty(updatedSiteId))
                {
                    // Show updated site in quotation grid without clearing anything
                    LoadUpdatedSiteForQuotation(Convert.ToInt32(updatedSiteId));
                }

                // Always show existing selected sites
                if (ViewState["SelectedSites"] != null)
                {
                    DataTable selectedSites = (DataTable)ViewState["SelectedSites"];
                    gvCurrentQuotation.DataSource = selectedSites;
                    gvCurrentQuotation.DataBind();
                    gvCurrentQuotation.Visible = true;
                }
            }
        }

        private void LoadUpdatedSiteForQuotation(int siteId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
            SELECT s.site_id, s.Name AS name, s.visualDescription, s.distanceToSite,
                   s.infrastructureDetails, s.terrainType, s.streetNumber, s.streetName,
                   s.suburb, s.city, s.postalCode, s.province, s.Site_Owner_Name,
                   STUFF((SELECT ', ' + st.typename
                          FROM Site_Survey ss
                          JOIN Survey_Type st ON ss.surveyType_id = st.surveyType_id
                          WHERE ss.site_id = s.site_id
                          FOR XML PATH('')), 1, 2, '') AS SurveyTypes
            FROM Site s
            WHERE s.site_id = @site_id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@site_id", siteId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataTable existingQuotationData;

                    // If user already had quotation grid items, keep them
                    if (ViewState["SelectedSites"] != null)
                    {
                        existingQuotationData = (DataTable)ViewState["SelectedSites"];
                    }
                    else
                    {
                        existingQuotationData = dt.Clone();
                    }

                    bool alreadyAdded = existingQuotationData.AsEnumerable()
                        .Any(r => r["site_id"].ToString() == siteId.ToString());

                    if (!alreadyAdded)
                    {
                        existingQuotationData.ImportRow(dt.Rows[0]);
                    }

                    ViewState["SelectedSites"] = existingQuotationData;

                    gvCurrentQuotation.DataSource = existingQuotationData;
                    gvCurrentQuotation.DataBind();
                    gvCurrentQuotation.Visible = true;
                }
            }
        }



        void LoadCustomerData(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT name FROM Customer WHERE emailAddress=@emailAddress", con);
                cmd.Parameters.AddWithValue("@emailAddress", email);
                con.Open();
                var name = cmd.ExecuteScalar();
                if (name != null)
                    txtCustomer.Text = name.ToString();
            }
        }

        private void LoadQuotationGrid(int quotation_id)
        {
            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Site", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvCurrentQuotation.DataSource = dt;
                gvCurrentQuotation.DataBind();
                gvCurrentQuotation.Visible = true;

            }
        }


        void LoadSites(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT s.site_id, s.Name AS name, s.visualDescription, s.distanceToSite,
                           s.infrastructureDetails, s.terrainType, s.streetNumber, s.streetName,s.suburb, s.city, s.postalCode, s.province, s.quotation_id,s.Site_Owner_Name
                    FROM Site s
                    INNER JOIN Quotation q ON s.quotation_id = q.quotation_id
                    INNER JOIN Customer c ON q.customer_id = c.customer_id
                    WHERE c.emailAddress = @emailAddress", con);

                cmd.Parameters.AddWithValue("@emailAddress", email);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSites.DataSource = dt;
                gvSites.DataBind();

                if (dt.Rows.Count == 0)
                {
                    gvSites.Visible = false;
                    //display a message saying no sites found
                    lblNoSites.Text = "You currently have no sites. Please add a new site to request a survey.";
                    lblNoSites.Visible = true;
                    btnAddNewSite.Visible = true;

                }
                else
                {
                    gvSites.Visible = true;
                    gvCurrentQuotation.Visible = true;
                    lblNoSites.Visible = false;
                    btnAddNewSite.Visible = true;

                    gvSites.DataSource = dt;
                    gvSites.DataBind();
                }
            }
        }

        protected void gvSites_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvSites.SelectedRow != null)
            {
                string selectedSiteID = gvSites.SelectedRow.Cells[1].Text; // Use Cells[1] if site_id is in second column

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(@"
                SELECT site_id, name, visualDescription, distanceToSite,
                       infrastructureDetails, terrainType, streetNumber, streetName,
                       suburb, city, postalCode, province, quotation_id, Site_Owner_Name
                FROM Site 
                WHERE site_id = @site_id", con);
                    cmd.Parameters.AddWithValue("@site_id", selectedSiteID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0) return;

                    // Retrieve all selected sites stored in ViewState
                    DataTable dtAllSelected;
                    if (ViewState["SelectedSites"] != null)
                    {
                        dtAllSelected = (DataTable)ViewState["SelectedSites"];
                    }
                    else
                    {
                        dtAllSelected = dt.Clone(); // create same structure
                    }

                    // Check if already selected to avoid duplicates
                    bool alreadyAdded = dtAllSelected.AsEnumerable()
                        .Any(r => r["site_id"].ToString() == selectedSiteID);

                    if (!alreadyAdded)
                    {
                        dtAllSelected.ImportRow(dt.Rows[0]);
                    }

                    // Store updated list of selected sites
                    ViewState["SelectedSites"] = dtAllSelected;

                    // Display ALL selected sites
                    gvCurrentQuotation.DataSource = dtAllSelected;
                    gvCurrentQuotation.DataBind();
                    gvCurrentQuotation.Visible = true;

                    // Save the last selected site id for editing
                    ViewState["SelectedSiteID"] = selectedSiteID;
                }
            }
        }

        protected void gvCurrentQuotation_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get selected site ID
            int siteId = Convert.ToInt32(gvCurrentQuotation.SelectedDataKey.Value);

            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Site WHERE site_id = @site_id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@site_id", siteId);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    //txtCustomer.Text = reader["Site_Owner_Name"].ToString();
                    /*  txtStartDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                      txtEndDate.Text = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                      txtCostPerHour.Text = "250"; // just an example value
                      txtTotalAmount.Text = "1000"; // example*/

                    // Store current Site ID for editing
                    ViewState["EditingSiteID"] = siteId;
                }
                con.Close();
            }

            btnEditSite.Visible = true;
        }

        protected void btnEditSite_Click(object sender, EventArgs e)
        {
            if (gvCurrentQuotation.SelectedRow == null)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a site first from the quotation grid.');", true);
                return;
            }

            // Get selected site ID (from DataKeyNames)
            int siteId = Convert.ToInt32(gvCurrentQuotation.SelectedDataKey.Value);

            Session["EditingSiteID"] = siteId;
            // Redirect to AddSite page with site_id and edit mode
            Response.Redirect($"AddSite.aspx?mode=edit&site_id={siteId}");
        }




        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string email = Session["Email"]?.ToString();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT  s.site_id, s.Name AS name, s.visualDescription, s.distanceToSite,
                           s.infrastructureDetails, s.terrainType, s.streetNumber, s.streetName,s.suburb, s.city, s.postalCode, s.province, s.quotation_id,s.Site_Owner_Name
                    FROM Site s
                    INNER JOIN Quotation q ON s.quotation_id = q.quotation_id
                    INNER JOIN Customer c ON q.customer_id = c.customer_id
                    WHERE c.emailAddress = @emailAddress AND s.Name LIKE @Search", con);

                cmd.Parameters.AddWithValue("@emailAddress", email);
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearchSite.Text + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvSites.DataSource = dt;
                gvSites.DataBind();
            }
        }

        protected void btnAddNewSite_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddSite.aspx");
        }

        protected void saveButton_Click(object sender, EventArgs e)
        {
            string emailAddress = Session["Email"]?.ToString();

            if (string.IsNullOrEmpty(emailAddress))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // Step 1: Get the logged-in customer_id
                int customerId = 0;
                using (SqlCommand cmdGetCustomer = new SqlCommand("SELECT customer_id FROM Customer WHERE emailAddress = @Email", con))
                {
                    cmdGetCustomer.Parameters.AddWithValue("@Email", emailAddress);
                    object result = cmdGetCustomer.ExecuteScalar();

                    if (result == null)
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = "Error: Customer not found.";
                        return;
                    }

                    customerId = Convert.ToInt32(result);
                }

                // Step 2: Insert a new quotation
                int newQuotationId = 0;
                string insertQuery = @"
            INSERT INTO Quotation (progress_status, initiation_date, customer_id)
            OUTPUT INSERTED.quotation_id
            VALUES ('Pending', @initiation_date, @customer_id)";

                using (SqlCommand cmdInsertQuotation = new SqlCommand(insertQuery, con))
                {
                    cmdInsertQuotation.Parameters.AddWithValue("@initiation_date", DateTime.Now);
                    cmdInsertQuotation.Parameters.AddWithValue("@customer_id", customerId);
                    newQuotationId = (int)cmdInsertQuotation.ExecuteScalar();
                }

                // Step 3: Link selected sites to quotation
                if (ViewState["SelectedSites"] != null)
                {
                    DataTable selectedSites = (DataTable)ViewState["SelectedSites"];

                    foreach (DataRow row in selectedSites.Rows)
                    {
                        int siteId = Convert.ToInt32(row["site_id"]);

                        using (SqlCommand cmdUpdateSite = new SqlCommand(
                            "UPDATE Site SET quotation_id = @quotation_id WHERE site_id = @site_id", con))
                        {
                            cmdUpdateSite.Parameters.AddWithValue("@quotation_id", newQuotationId);
                            cmdUpdateSite.Parameters.AddWithValue("@site_id", siteId);
                            cmdUpdateSite.ExecuteNonQuery();
                        }
                    }
                }

                con.Close();
            }

            // Step 4: UI feedback — hide grids and show confirmation
            gvSites.Visible = false;
            gvCurrentQuotation.Visible = false;
            lblNoSites.Visible = false;

            lblMessage.Visible = true;
            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Font.Bold = true;
            lblMessage.Font.Size = 18;
            lblMessage.Text = "Quotation created successfully!";


        }


        protected void btnClearSelection_Click(object sender, EventArgs e)
        {
            ViewState["SelectedSites"] = null;
            gvCurrentQuotation.DataSource = null;
            gvCurrentQuotation.DataBind();
        }

    }
}