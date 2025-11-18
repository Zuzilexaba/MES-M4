using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace surveyManagement
{
    public partial class addSite : System.Web.UI.Page
    {
        private static List<addSite> siteRequests = new List<addSite>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSurveyTypes();
                string mode = Request.QueryString["mode"];
                string siteId = Request.QueryString["site_id"];

                if (mode == "edit" && !string.IsNullOrEmpty(siteId))
                {
                    LoadSiteDetails(Convert.ToInt32(siteId));
                    btnSubmit.Text = "Update Site";
                }
                else
                {
                    btnSubmit.Text = "Add Site";
                }
            }
        }

        // ✅ Load all survey types into dropdown
        private void LoadSurveyTypes()
        {
            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT surveyType_id, typename FROM Survey_Type";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chkSurveyTypes.DataSource = dt;
                chkSurveyTypes.DataTextField = "typename";
                chkSurveyTypes.DataValueField = "surveyType_id";
                chkSurveyTypes.DataBind();

               // chkSurveyTypes.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Survey Type --", ""));
            }
        }
        private void LoadSiteDetails(int siteId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"SELECT s.*, st.surveyType_id 
                                 FROM Site s 
                                 LEFT JOIN Site_Survey st ON s.site_id = st.site_id
                                 WHERE s.site_id = @site_id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@site_id", siteId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                List<int> selectedSurveyIds = new List<int>();

                while (reader.Read())
                {
                    txtSiteName.Text = reader["Name"].ToString();
                    txtVisualDescription.Text = reader["VisualDescription"].ToString();
                    txtDistanceToSite.Text = reader["DistanceToSite"].ToString();
                    txtInfrastructureDetails.Text = reader["InfrastructureDetails"].ToString();
                    ddlTerrainType.SelectedValue = reader["TerrainType"].ToString();
                    txtStreetNumber.Text = reader["StreetNumber"].ToString();
                    txtStreetName.Text = reader["StreetName"].ToString();
                    txtSuburb.Text = reader["Suburb"].ToString();
                    txtCity.Text = reader["City"].ToString();
                    ddlProvince.SelectedValue = reader["Province"].ToString();
                    txtPostalCode.Text = reader["PostalCode"].ToString();
                    txtSiteOwner.Text = reader["Site_Owner_Name"].ToString();

                    if (reader["surveyType_id"] != DBNull.Value)
                        selectedSurveyIds.Add(Convert.ToInt32(reader["surveyType_id"]));
                }
                reader.Close();
                con.Close();

                // ✅ Preselect the survey types associated with this site
                foreach (ListItem item in chkSurveyTypes.Items)
                {
                    if (!string.IsNullOrEmpty(item.Value)) // ✅ Skip placeholders
                    {
                        int surveyTypeId = Convert.ToInt32(item.Value);
                        if (selectedSurveyIds.Contains(surveyTypeId))
                        {
                            item.Selected = true;
                        }
                    }
                }
            }
        }

        protected void btnAddSite_Click(object sender, EventArgs e)
        {
            // Validate required fields
            txtSiteOwner.Text = "";
            txtSiteName.Text = "";
            txtVisualDescription.Text = "";
            txtDistanceToSite.Text = "";
            txtInfrastructureDetails.Text = "";
            ddlTerrainType.SelectedIndex = 0;
            txtStreetNumber.Text = "";
            txtStreetName.Text = "";
            txtSuburb.Text = "";
            txtCity.Text = "";
            ddlProvince.SelectedIndex = 0;
            txtPostalCode.Text = "";
            chkSurveyTypes.ClearSelection();

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "You can now add another site.";
            btnSubmit.Text = "Add Site";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;
            string emailAddress = Session["Email"]?.ToString();

            if (string.IsNullOrWhiteSpace(txtSiteName.Text) || string.IsNullOrWhiteSpace(txtSiteOwner.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please fill in all required fields.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // 1️⃣ Get Customer ID from email
                    int customerId;
                    using (SqlCommand getCustomer = new SqlCommand("SELECT customer_id FROM Customer WHERE emailAddress = @email", con))
                    {
                        getCustomer.Parameters.AddWithValue("@email", emailAddress);
                        object result = getCustomer.ExecuteScalar();
                        if (result == null)
                        {
                            lblMessage.Text = "Customer not found.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                        customerId = Convert.ToInt32(result);
                    }

                    // 2️⃣ Check if a pending quotation exists
                    int quotation_id;
                    using (SqlCommand checkQuotation = new SqlCommand(@"
                        SELECT quotation_id FROM Quotation 
                        WHERE customer_id = @customer_id AND progress_status = 'Pending'", con))
                    {
                        checkQuotation.Parameters.AddWithValue("@customer_id", customerId);
                        object existingQuotation = checkQuotation.ExecuteScalar();

                        if (existingQuotation != null)
                        {
                            quotation_id = Convert.ToInt32(existingQuotation);
                        }
                        else
                        {
                            // ✅ Create a new quotation if none exists
                            using (SqlCommand insertQuotation = new SqlCommand(@"
                                INSERT INTO Quotation 
                                (customer_id, initiation_date, progress_status) 
                                OUTPUT INSERTED.quotation_id 
                                VALUES (@customer_id, GETDATE(), 'Pending')", con))
                            {
                                insertQuotation.Parameters.AddWithValue("@customer_id", customerId);
                                quotation_id = Convert.ToInt32(insertQuotation.ExecuteScalar());
                            }
                        }
                    }

                        // 3️⃣ Insert new site
                        int newSiteId;
                    using (SqlCommand insertSite = new SqlCommand(@"
                INSERT INTO Site 
                (quotation_id, Name, VisualDescription, DistanceToSite, InfrastructureDetails,
                 TerrainType, StreetNumber, StreetName, Suburb, City, Province, PostalCode, Site_Owner_Name)
                OUTPUT INSERTED.site_id
                VALUES (@quotation_id, @Name, @VisualDescription, @DistanceToSite, @InfrastructureDetails,
                        @TerrainType, @StreetNumber, @StreetName, @Suburb, @City, @Province, @PostalCode, @Site_Owner_Name)", con))
                    {
                        insertSite.Parameters.AddWithValue("@quotation_id", quotation_id);
                        insertSite.Parameters.AddWithValue("@Name", txtSiteName.Text);
                        insertSite.Parameters.AddWithValue("@VisualDescription", txtVisualDescription.Text);
                        insertSite.Parameters.AddWithValue("@DistanceToSite", txtDistanceToSite.Text);
                        insertSite.Parameters.AddWithValue("@InfrastructureDetails", txtInfrastructureDetails.Text);
                        insertSite.Parameters.AddWithValue("@TerrainType", ddlTerrainType.SelectedValue);
                        insertSite.Parameters.AddWithValue("@StreetNumber", txtStreetNumber.Text);
                        insertSite.Parameters.AddWithValue("@StreetName", txtStreetName.Text);
                        insertSite.Parameters.AddWithValue("@Suburb", txtSuburb.Text);
                        insertSite.Parameters.AddWithValue("@City", txtCity.Text);
                        insertSite.Parameters.AddWithValue("@Province", ddlProvince.SelectedValue);
                        insertSite.Parameters.AddWithValue("@PostalCode", txtPostalCode.Text);
                        insertSite.Parameters.AddWithValue("@Site_Owner_Name", txtSiteOwner.Text);

                        newSiteId = (int)insertSite.ExecuteScalar();
                    }

                    // 4️⃣ Link selected survey types in Site_Survey table
                    foreach (ListItem item in chkSurveyTypes.Items)
                    {
                        if (item.Selected && !string.IsNullOrEmpty(item.Value))
                        {
                            int surveyTypeId = Convert.ToInt32(item.Value);
                            using (SqlCommand linkSurvey = new SqlCommand(@"
                        INSERT INTO Site_Survey (site_id, surveyType_id)
                        VALUES (@site_id, @surveyType_id)", con))
                            {
                                linkSurvey.Parameters.AddWithValue("@site_id", newSiteId);
                                linkSurvey.Parameters.AddWithValue("@surveyType_id", surveyTypeId);
                                linkSurvey.ExecuteNonQuery();
                            }
                        }
                        
                    }
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Site  added successfully!";

                    Response.Redirect("RequestSurvey.aspx?updated=true");
                    

                }
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error: " + ex.Message;
            }
        }
    }
}
