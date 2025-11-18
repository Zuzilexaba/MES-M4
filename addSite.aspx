<%@ Page Title="Request Survey" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="addSite.aspx.cs" Inherits="surveyManagement.addSite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <h2 class="text-center mb-4" style="color:#2a5d84;">Request Survey</h2>

    <!-- Site Details Section -->
    <div class="form-section mb-3">
        <h3>Site Details</h3>

        <label>Site Owner *</label>
        <asp:TextBox ID="txtSiteOwner" runat="server" CssClass="form-control mb-2" />

        <label>Site Name *</label>
        <asp:TextBox ID="txtSiteName" runat="server" CssClass="form-control mb-2" />

        <label>Visual Description</label>
        <asp:TextBox ID="txtVisualDescription" runat="server" TextMode="MultiLine" CssClass="form-control mb-2" />

        <label>Distance to Site (km)</label>
        <asp:TextBox ID="txtDistanceToSite" runat="server" CssClass="form-control mb-2" />

        <label>Infrastructure Details</label>
        <asp:TextBox ID="txtInfrastructureDetails" runat="server" TextMode="MultiLine" CssClass="form-control mb-2" />

        <label>Terrain Type</label>
        <asp:DropDownList ID="ddlTerrainType" runat="server" CssClass="form-control mb-2">
            <asp:ListItem Text="Select Terrain" Value="" />
            <asp:ListItem Text="Flat Land" Value="Flat" />
            <asp:ListItem Text="Mountainous" Value="Mountainous" />
            <asp:ListItem Text="Forest Area" Value="Forest" />
            <asp:ListItem Text="Urban/Residential" Value="Urban" />
            <asp:ListItem Text="River/Marsh" Value="Water" />
             <asp:ListItem Text="Farmland" Value="Farmland" />
             <asp:ListItem Text="Bridge/Dam" Value="Bridge" />
             <asp:ListItem Text="Road and Paths" Value="Road and Path" />
             <asp:ListItem Text="Rocky" Value="Rockey" />
             <asp:ListItem Text="Steep land" Value="Steep" />
        </asp:DropDownList>
    </div>

    <!-- Address Section -->
    <div class="form-section mb-3">
        <h3>Physical Address</h3>

        <label>Street Number *</label>
        <asp:TextBox ID="txtStreetNumber" runat="server" CssClass="form-control mb-2" />

        <label>Street Name *</label>
        <asp:TextBox ID="txtStreetName" runat="server" CssClass="form-control mb-2" />

        <label>Suburb *</label>
        <asp:TextBox ID="txtSuburb" runat="server" CssClass="form-control mb-2" />

        <label>City *</label>
        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control mb-2" />

        <label>Province *</label>
        <asp:DropDownList ID="ddlProvince" runat="server" CssClass="form-control mb-2">
            <asp:ListItem Text="-- Select Province --" Value="" />
            <asp:ListItem Text="Eastern Cape" Value="Eastern Cape" />
            <asp:ListItem Text="Free State" Value="Free State" />
            <asp:ListItem Text="Gauteng" Value="Gauteng" />
            <asp:ListItem Text="KwaZulu-Natal" Value="KwaZulu-Natal" />
            <asp:ListItem Text="Limpopo" Value="Limpopo" />
            <asp:ListItem Text="Mpumalanga" Value="Mpumalanga" />
            <asp:ListItem Text="Northern Cape" Value="Northern Cape" />
            <asp:ListItem Text="North West" Value="North West" />
            <asp:ListItem Text="Western Cape" Value="Western Cape" />
        </asp:DropDownList>

        <label>Postal Code *</label>
        <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control mb-2" />
    </div>

    <div class="form-section mb-3">
        <h3>Select Survey Types</h3>
         <asp:CheckBoxList ID="chkSurveyTypes" runat="server" CssClass="mb-2">
            <asp:ListItem Text="Topographical Survey" Value="1" />
            <asp:ListItem Text="land and Construction Survey" Value="2" />
            <asp:ListItem Text="Mine Survey" Value="3" />
            <asp:ListItem Text="GIS Survey" Value="4" />
            <asp:ListItem Text="Power line Survey" Value="5" />
        </asp:CheckBoxList>
    </div>

    <!-- Buttons & Messages -->
    <div class="form-section text-center">
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="mb-3 d-block"></asp:Label>
        <asp:Button ID="btnAddSite" runat="server" Text="Add Another Site" CssClass="btn btn-secondary me-2" OnClick="btnAddSite_Click" />
        <asp:Button ID="btnSubmit" runat="server" Text="Submit Request" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
    </div>

</asp:Content>
