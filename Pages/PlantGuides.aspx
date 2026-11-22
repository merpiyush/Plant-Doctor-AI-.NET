<%@ Page Title="Plant Guides" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PlantGuides.aspx.cs" Inherits="PlantDoctorAI.Pages.PlantGuides" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head">
    <h1 class="page-title">Plant Guides</h1>
    <p class="page-sub">Browse plants and learn about their watering, sunlight, and care routines from our horticultural database.</p>
</div>

<div class="search-bar" style="display:flex; gap:10px; margin-bottom:18px;">
    <div class="input-wrap" style="flex:1;">
        <span class="input-icon"><span class="ico">🔍</span></span>
        <asp:TextBox ID="txtSearch" runat="server" CssClass="pd-input has-icon" placeholder="Search plants by common or botanical name..." />
    </div>
    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="btnSearch_Click" />
    <asp:Button ID="btnReset" runat="server" CssClass="btn btn-outline" Text="Clear" OnClick="btnReset_Click" Visible="false" />
</div>

<div class="tabs">
    <a href="PlantGuides.aspx" class="<%= Tab("All") %>">All</a>
    <a href="PlantGuides.aspx?cat=Indoor" class="<%= Tab("Indoor") %>">Indoor</a>
    <a href="PlantGuides.aspx?cat=Flowering" class="<%= Tab("Flowering") %>">Flowering</a>
    <a href="PlantGuides.aspx?cat=Succulents" class="<%= Tab("Succulents") %>">Succulents</a>
    <a href="PlantGuides.aspx?cat=Herbs" class="<%= Tab("Herbs") %>">Herbs</a>
</div>

<asp:Panel ID="pnlNoResults" runat="server" Visible="false" CssClass="card card-pad" style="text-align:center; padding:36px; margin:20px 0;">
    <div style="font-size:40px; margin-bottom:12px;">🌿</div>
    <h3 style="margin-bottom:8px;">No plants found</h3>
    <p class="page-sub" style="margin-bottom:16px;">We could not find any plants matching your query in the database.</p>
    <a href="PlantGuides.aspx" class="btn btn-primary btn-sm">View All Plants</a>
</asp:Panel>

<div class="plant-grid cols-4">
    <asp:Repeater ID="rptPlants" runat="server">
        <ItemTemplate>
            <a class="plant-card" href='PlantDetails.aspx?plant=<%# Server.UrlEncode(Eval("Name").ToString()) %>'>
                <img src='<%# Eval("Image") %>' alt='<%# Eval("Name") %>' />
                <div class="plant-card-body">
                    <div class="plant-card-name"><%# Eval("Name") %></div>
                    <div class="plant-card-sub"><%# Eval("Latin") %></div>
                    <div class="plant-card-meta"><%# Eval("Category") %> &bull; <%# Eval("Difficulty") %></div>
                </div>
            </a>
        </ItemTemplate>
    </asp:Repeater>
</div>
</asp:Content>
