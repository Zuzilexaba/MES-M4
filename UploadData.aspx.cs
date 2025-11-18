using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MES_M4
{
    public partial class UploadData : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                pnlSites.Visible = false;
                pnlUploadData.Visible = false;
            }
        }

        // 🔍 Search site by name
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (!string.IsNullOrEmpty(search))
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT site_id, name, quotation_id, Site_Owner_Name 
                                     FROM Site
                                     WHERE name LIKE '%' + @search + '%'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@search", search);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }

                pnlSites.Visible = true;
                pnlUploadData.Visible = false;
            }
            else
            {
                pnlSites.Visible = false;
                pnlUploadData.Visible = false;
            }
        }

        // 📋 Handle "Upload Data" button in GridView
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UploadData")
            {
                string siteId = e.CommandArgument.ToString();

                // Show only the selected row
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT site_id, name, quotation_id, Site_Owner_Name 
                                     FROM Site 
                                     WHERE site_id = @site_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@site_id", siteId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }

                // Store site ID for saving survey data later
                ViewState["SelectedSiteID"] = siteId;

                pnlSites.Visible = true;
                pnlUploadData.Visible = true;
            }
        }

        // 💾 Save button click
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 🟡 Validate if site is selected
                if (ViewState["SelectedSiteID"] == null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert1",
                        "Swal.fire('Warning!', 'Please select a site first.', 'warning');", true);
                    return;
                }

                string siteId = ViewState["SelectedSiteID"].ToString();
                string soilType = DropDownList1.SelectedValue;
                string observedFeatures = TextBox1.Text.Trim();
                string zoningInfo = TextBox2.Text.Trim();
                string status = DropDownList2.SelectedValue;
                string siteSketch = TextBox3.Text.Trim();
                string siteElevation = TextBox4.Text.Trim();

                // 🟡 Validate dropdowns and textboxes
                if (soilType == "Select" || string.IsNullOrEmpty(soilType))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert2",
                        "Swal.fire('Warning!', 'Please select a soil type.', 'warning');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(observedFeatures))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert3",
                        "Swal.fire('Warning!', 'Please enter observed features.', 'warning');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(zoningInfo))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert4",
                        "Swal.fire('Warning!', 'Please enter zoning information.', 'warning');", true);
                    return;
                }

                if (status == "Select" || string.IsNullOrEmpty(status))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert5",
                        "Swal.fire('Warning!', 'Please select a status.', 'warning');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(siteSketch))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert6",
                        "Swal.fire('Warning!', 'Please enter a site sketch URL or description.', 'warning');", true);
                    return;
                }

                if (string.IsNullOrWhiteSpace(siteElevation))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert7",
                        "Swal.fire('Warning!', 'Please enter site elevation details.', 'warning');", true);
                    return;
                }

                // ✅ Insert into DB
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Survey_Data
                            (site_id, soil_type, observed_features, zoning_info, status, site_sketch_url, site_elevation)
                             VALUES (@site_id, @soil_type, @observed_features, @zoning_info, @status, @site_sketch_url, @site_elevation)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@site_id", siteId);
                        cmd.Parameters.AddWithValue("@soil_type", soilType);
                        cmd.Parameters.AddWithValue("@observed_features", observedFeatures);
                        cmd.Parameters.AddWithValue("@zoning_info", zoningInfo);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@site_sketch_url", siteSketch);
                        cmd.Parameters.AddWithValue("@site_elevation", siteElevation);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // ✅ Success alert
                ScriptManager.RegisterStartupScript(this, GetType(), "alert8",
                    "Swal.fire('Success!', 'Survey data uploaded successfully!', 'success');", true);
            }
            catch (Exception ex)
            {
                // ❌ Error alert
                ScriptManager.RegisterStartupScript(this, GetType(), "alert9",
                    $"Swal.fire('Error!', '{ex.Message.Replace("'", "\\'")}', 'error');", true);
            }
        }

        // ❌ Cancel button click
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                // Hide upload panel and clear label
                pnlUploadData.Visible = false;
                Label1.Text = "";

                // If there’s a search term, reload GridView with filtered results
                if (!string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    txtSearch_TextChanged(null, null);

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert1",
                        "Swal.fire('Cancelled', 'Upload cancelled. Showing search results again.', 'info');", true);
                }
                else
                {
                    pnlSites.Visible = false;

                    ScriptManager.RegisterStartupScript(this, GetType(), "alert2",
                        "Swal.fire('Cancelled', 'Upload cancelled. No site selected.', 'info');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert3",
                    $"Swal.fire('Error!', '{ex.Message.Replace("'", "\\'")}', 'error');", true);
            }
        }

    }
}
