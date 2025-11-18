<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RequestSurvey.aspx.cs" Inherits="surveyManagement.RequestSurvey" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Request a Survey</title>
    <style>
        body {
            background: url('Pics/Background.jpg') no-repeat center center fixed;
            background-size: cover;
            font-family: Arial;
            color: #fff;
            overflow-x: auto;
        }
        .section {
            background: rgba(0,0,0,0.6);
            padding: 20px;
            border-radius: 15px;
            margin-bottom: 20px;
            width: 95%;
            margin-left: auto;
            margin-right: auto;
            overflow-x: auto; 
        }
        .grid {
            width: 100%;
            border-collapse: collapse;
            min-width: 1000px;
        }
        .grid th, .grid td {
            padding: 8px;
            border: 1px solid #ccc;
            color: #000;
            background: #fff;
            white-space: nowrap;
        }
        .btn {
            padding: 8px 16px;
            border: none;
            border-radius: 8px;
            background-color: #4CAF50;
            color: white;
            cursor: pointer;
        }
        .btn:hover {
            background-color: #45a049;
        }
        .title {
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="section">
            <div class="title">New Quotation</div>

            <asp:Label Text="Total Amount:" runat="server" />
            <asp:TextBox ID="txtTotalAmount" runat="server" /><br /><br />

            <asp:GridView ID="gvCurrentQuotation" runat="server" AutoGenerateColumns="False" 
                    CssClass="grid" DataKeyNames="site_id"
                    AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvCurrentQuotation_SelectedIndexChanged">

                <Columns>
                    <asp:BoundField DataField="site_id" HeaderText="Site ID" />
                     <asp:BoundField DataField="name" HeaderText="Site Name" />
                     <asp:BoundField DataField="VisualDescription" HeaderText="Description" />
                     <asp:BoundField DataField="DistanceToSite" HeaderText="Distance" />
                     <asp:BoundField DataField="infrastructureDetails" HeaderText ="infrastuctureDetails" />
                     <asp:BoundField DataField="terrainType" HeaderText="terrainType" />
                     <asp:BoundField DataField="streetNumber" HeaderText="streetNumber" />
                     <asp:BoundField DataField="streetName" HeaderText="streetName" />
                     <asp:BoundField DataField="Suburb" HeaderText="Suburb" />
                     <asp:BoundField DataField="city" HeaderText="city" />
                     <asp:BoundField DataField="province" HeaderText="province" />
                     <asp:BoundField DataField="postalCode" HeaderText="postalCode" />
                     <asp:BoundField DataField="quotation_id" HeaderText="quotation_id" />
                     <asp:BoundField DataField="Site_Owner_Name" HeaderText="Site_Owner_Name" />
                </Columns>
            </asp:GridView>
            <br />
            <asp:Button ID="btnEditSite" runat="server" Text="Edit Site" CssClass="btn" OnClick="btnEditSite_Click" />
            <asp:Button ID="BtnClear" runat="server" Text="Clear Selected Sites" CssClass="btn" OnClick="btnClearSelection_Click" />
             <asp:Button ID="saveButton" runat="server" Text="Save quotation" CssClass="btn" OnClick="saveButton_Click" />
           <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="mb-3 d-block"></asp:Label><br />
          
           </div>

        <div class="section">
            <div class="title">Summary</div>

            <asp:Label Text="Search Site by Name:" runat="server" />
            <asp:TextBox ID="txtSearchSite" runat="server" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" /><br /><br />

            <asp:Label Text="Customer:" runat="server" />
            <asp:TextBox ID="txtCustomer" runat="server" ReadOnly="true" /><br /><br />

            <asp:GridView ID="gvSites" runat="server" AutoGenerateColumns="False" CssClass="grid"
                          OnSelectedIndexChanged="gvSites_SelectedIndexChanged">
                <Columns>
                    <asp:CommandField ShowSelectButton="True" SelectText="Select" />
                    <asp:BoundField DataField="site_id" HeaderText="Site ID" />
                    <asp:BoundField DataField="name" HeaderText="Site Name" />
                    <asp:BoundField DataField="VisualDescription" HeaderText="Description" />
                    <asp:BoundField DataField="DistanceToSite" HeaderText="Distance" />
                    <asp:BoundField DataField="infrastructureDetails" HeaderText ="infrastuctureDetails" />
                    <asp:BoundField DataField="terrainType" HeaderText="terrainType" />
                    <asp:BoundField DataField="streetNumber" HeaderText="streetNumber" />
                    <asp:BoundField DataField="streetName" HeaderText="streetName" />
                    <asp:BoundField DataField="Suburb" HeaderText="Suburb" />
                    <asp:BoundField DataField="city" HeaderText="city" />
                    <asp:BoundField DataField="province" HeaderText="province" />
                    <asp:BoundField DataField="postalCode" HeaderText="postalCode" />
                    <asp:BoundField DataField="quotation_id" HeaderText="quotation_id" />
                    <asp:BoundField DataField="Site_Owner_Name" HeaderText="Site_Owner_Name" />
                </Columns>
            </asp:GridView>
              <asp:Label ID="lblNoSites" runat="server" ForeColor="Red" CssClass="mb-3 d-block"></asp:Label><br />
            <br />
           <asp:Button ID="btnAddNewSite" runat="server" Text="Add New Site" CssClass="btn" OnClick="btnAddNewSite_Click" />
           
        </div>
    </form>
</body>
</html>
