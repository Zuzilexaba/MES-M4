<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="MES_M4.Payment" %>
<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title><%: Page.Title %> - My ASP.NET Application</title>

    <asp:PlaceHolder runat="server">
        <%: Scripts.Render("~/bundles/modernizr") %>
    </asp:PlaceHolder>
    <webopt:bundlereference runat="server" path="~/Content/css" />
    <link runat="server" href="Images/MESMainLogoInvi.png" rel="shortcut icon" type="image/x-icon" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css">

</head>
<body>
    <!-- Top Navigation Bar -->
    <div class="navbar navbar-expand-lg navbar-dark fixed-top shadow-sm" style="background-color: #003366;">
        <div class="container-fluid d-flex justify-content-between align-items-center">

            <!-- Left: Logo -->
            <div class="d-flex align-items-center">
                <img runat="server" src="Images/MESLogo.jpeg" alt="MES Logo" />
                <span class="navbar-brand mb-0 h5 text-white" style="margin-left:40px">Survey Management System</span>
            </div>

            <!-- Right: User Info and Logout -->
            <div class="d-flex align-items-center text-black">
                <span class="me-3">Logged in as: <strong><%= Session["Email"] %></strong></span>
                
                <a href="Home.aspx" title="Logout" class="text-black ms-3" onclick="return confirm('Are you sure you want to log out?')";>
                    <i class="bi bi-box-arrow-right" style="font-size: 1.5rem;"></i>
                </a>
            </div>
        </div>
    </div>
    <form runat="server">
        <div class="row">
            <section class="col-md-2">
            </section>
            <section class="col-md-8 mission-section">
        <div class="container mt-5">
            <!--div class="card shadow border-0"-->
            <div>
                <div class="card-header text-black text-center" style="margin-top:100px;">
                    <h4><b>My Payments</b></h4>
                </div>

                <div class="card-body" style="background-image: url('Images/survey_bg.jpg'); background-size: cover; background-position: center;">

                    <!-- Search box -->
                    <div class="mb-3">
                        <label class="form-label fw-bold text-white">Search By Quotation:</label>
                        <br />
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control w-50" 
                        AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" 
                        placeholder="Enter quotation ID"></asp:TextBox>
                        <hr />
                        <div style="width: 900px; overflow-x: auto;">
                        <!-- Data Grid -->
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="quotation_id" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <AlternatingRowStyle BackColor="White" />
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" SelectText="Select" />
                                <asp:BoundField DataField="quotation_id" HeaderText="quotation_id" ReadOnly="True" />
                                <asp:BoundField DataField="progress_status" HeaderText="progress_status" />
                                <asp:BoundField DataField="initiation_date" HeaderText="initiation_date" />
                                <asp:BoundField DataField="estimated_start_date" HeaderText="estimated_start_date" />
                                <asp:BoundField DataField="estimated_end_date" HeaderText="estimated_end_date" />
                                <asp:BoundField DataField="customer_id" HeaderText="customer_id" />
                                <asp:BoundField DataField="average_cost_per_hour" HeaderText="average_cost_per_hour" />
                                <asp:BoundField DataField="cost_per_unit_land" HeaderText="cost_per_unit_land" />
                                <asp:BoundField DataField="total_amount" HeaderText="total_amount" />
                            </Columns>
                            <EditRowStyle BackColor="#2461BF" />
                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#EFF3FB" />
                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                            <SortedDescendingHeaderStyle BackColor="#4870BE" />
                        </asp:GridView>
                            </div>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:connString %>" SelectCommand="SELECT quotation_id, progress_status, initiation_date, estimated_start_date, estimated_end_date, customer_id, average_cost_per_hour, cost_per_unit_land, total_amount FROM Quotation WHERE (quotation_id = @id)">
                            <SelectParameters>
                                <asp:ControlParameter Name="id" ControlID="txtSearch" PropertyName="Text" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:connString %>" SelectCommand="SELECT TOP (1) amountPaid FROM Payment WHERE (quotation_id = @id) ORDER BY payment_id DESC">
                            <SelectParameters>
                                <asp:Parameter Name="id" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:connString %>" SelectCommand="SELECT TOP (1) paymentDate FROM Payment WHERE (quotation_id = @id) ORDER BY payment_id DESC">
                            <SelectParameters>
                                <asp:Parameter Name="id" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <hr />
                        <br />
                        &nbsp;</div>

                    <!-- Amount details section -->
                    <div class="mission-section p-4 rounded text-center mt-4" style="width: 320px;">
                        <div class="mb-2">
                            <label class="form-label fw-bold">Amount Due:</label>
                            <asp:TextBox ID="txtAmountDue" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                        <div class="mb-2">
                            <label class="form-label fw-bold">Amount Paid:</label>
                            <asp:TextBox ID="txtAmountPaid" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                        <div class="mb-2">
                            <label class="form-label fw-bold">Payment Date:</label>
                            <asp:TextBox ID="txtPaymentDate" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-bold">Total Amount:</label>
                            <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                    </div>


                    <!-- Buttons -->
                    <div class="mt-4">
                        <a href="AddPayment.aspx" class="btn btn-primary px-4 me-3">Add Payment</a>
                        <a href="LoggedInViewer.aspx" class="btn btn-danger px-4">CANCEL</a>
                    </div>
                </div>
            </div>
            </div>
                </section>
            <section class="col-md-2"></section>
        </div>
    </form>
    
</body>
</html>
