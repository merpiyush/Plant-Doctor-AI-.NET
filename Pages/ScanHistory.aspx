<%@ Page Title="Scan History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ScanHistory.aspx.cs" Inherits="PlantDoctorAI.Pages.ScanHistory" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head" style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:12px;">
    <div>
        <h1 class="page-title">Scan History</h1>
        <p class="page-sub">All your AI diagnostic check-ups stored in your MySQL database.</p>
    </div>
    <a href="ScanPlant.aspx" class="btn btn-primary btn-sm"><span class="ico">📷</span> Scan New Plant</a>
</div>

<div class="tabs">
    <a href="ScanHistory.aspx" class="<%= Tab("All") %>">All</a>
    <a href="ScanHistory.aspx?status=Healthy" class="<%= Tab("Healthy") %>">Healthy</a>
    <a href="ScanHistory.aspx?status=Warning" class="<%= Tab("Warning") %>">Needs Attention</a>
    <a href="ScanHistory.aspx?status=Disease" class="<%= Tab("Disease") %>">Disease</a>
</div>

<asp:Panel ID="pnlNoScans" runat="server" Visible="false" CssClass="card card-pad" style="text-align:center; padding:36px; margin:20px 0;">
    <div style="font-size:40px; margin-bottom:12px;">📷</div>
    <h3 style="margin-bottom:8px;">No scans found</h3>
    <p class="page-sub" style="margin-bottom:16px;">There are no scans recorded under this category in your database.</p>
    <a href="ScanPlant.aspx" class="btn btn-primary btn-sm">Take Your First Scan</a>
</asp:Panel>

<div class="row-list">
    <asp:Repeater ID="rptScans" runat="server">
        <ItemTemplate>
            <div class="row-card">
                <div class="row-left">
                    <img class="row-thumb" src='<%# Eval("Image") %>' alt='<%# Eval("PlantName") %>' />
                    <div>
                        <div class="row-title"><%# Eval("PlantName") %></div>
                        <div class="row-sub"><%# Eval("ScanDate") %></div>
                    </div>
                </div>
                <div class="row-right">
                    <span class='badge <%# Eval("BadgeClass") %>'><%# Eval("Diagnosis") %></span>
                    <a class="btn btn-outline btn-sm" href='<%# Eval("ResultPage") %>'>View Result</a>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
</asp:Content>
