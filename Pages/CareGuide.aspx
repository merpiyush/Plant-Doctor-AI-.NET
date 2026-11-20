<%@ Page Title="Plant Care Guide" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CareGuide.aspx.cs" Inherits="PlantDoctorAI.Pages.CareGuide" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">

<div class="care-top-nav no-print">
    <a href="PlantGuides.aspx" class="back-btn" title="Back to Plant Guides">&larr;</a>
    <div class="care-breadcrumbs">
        <a href="Dashboard.aspx">Home</a> &rsaquo; 
        <a href="PlantGuides.aspx">Plant Guides</a> &rsaquo; 
        <a href='PlantDetails.aspx?plant=<%= Server.UrlEncode(CurrentPlant.Name) %>'><%= CurrentPlant.Name %></a> &rsaquo; 
        <span>Care Guide</span>
    </div>
</div>

<div class="page-head no-print">
    <h1 class="page-title">Comprehensive Plant Care Guide</h1>
    <p class="page-sub">Master horticultural watering routines, optimal sunlight, soil nutrients, and troubleshooting for your plants.</p>
</div>

<!-- Plant Selector and Category Tabs -->
<div class="care-selector-bar no-print">
    <div class="tabs" style="margin-bottom:12px">
        <a href="CareGuide.aspx" class="<%= TabClass("All") %>">All Plants</a>
        <a href="CareGuide.aspx?cat=Indoor" class="<%= TabClass("Indoor") %>">Indoor</a>
        <a href="CareGuide.aspx?cat=Flowering" class="<%= TabClass("Flowering") %>">Flowering</a>
        <a href="CareGuide.aspx?cat=Succulents" class="<%= TabClass("Succulents") %>">Succulents</a>
        <a href="CareGuide.aspx?cat=Herbs" class="<%= TabClass("Herbs") %>">Herbs</a>
    </div>

    <div class="care-dropdown-wrap">
        <label for="<%= ddlPlants.ClientID %>" class="care-select-label"><strong>Select Plant:</strong></label>
        <div class="input-wrap">
            <asp:DropDownList ID="ddlPlants" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPlants_SelectedIndexChanged" CssClass="pd-input" style="max-width:320px; font-weight:600;" />
        </div>
    </div>
</div>

<!-- Feedback Alert Banner -->
<asp:Label ID="lblStatusAlert" runat="server" Visible="false" />

<!-- Hero Section -->
<div class="plant-hero">
    <img src="<%= CurrentPlant.Image %>" alt="<%= CurrentPlant.Name %>" />
    <div class="plant-hero-text">
        <h2><%= CurrentPlant.Name %> Care Guide</h2>
        <span><%= CurrentPlant.Latin %></span>
    </div>
    <span class="plant-hero-badge"><%= CurrentPlant.Category %> &bull; <%= CurrentPlant.Difficulty %></span>
</div>

<p class="plant-desc"><%= CurrentPlant.Description %></p>

<!-- Vital Care Metrics Grid -->
<div class="tile-grid cols-4">
    <div class="tile">
        <div class="tile-icon"><span class="ico">💧</span></div>
        <div class="tile-value"><%= CurrentPlant.WaterFrequency %></div>
        <div class="tile-label">Watering Schedule</div>
    </div>
    <div class="tile">
        <div class="tile-icon"><span class="ico">☀️</span></div>
        <div class="tile-value"><%= CurrentPlant.SunlightRequirement %></div>
        <div class="tile-label">Sunlight Exposure</div>
    </div>
    <div class="tile">
        <div class="tile-icon"><span class="ico">🌡️</span></div>
        <div class="tile-value"><%= CurrentPlant.TemperatureRange %></div>
        <div class="tile-label">Ideal Temperature</div>
    </div>
    <div class="tile">
        <div class="tile-icon"><span class="ico">💦</span></div>
        <div class="tile-value"><%= CurrentPlant.HumidityRequirement %></div>
        <div class="tile-label">Humidity Level</div>
    </div>
</div>

<!-- Interactive Care Actions & Watering Log -->
<div class="care-action-card no-print">
    <div class="care-action-info">
        <div class="care-action-stat">
            <span>Last Hydration Checked</span>
            <strong><%= LastWateredDisplay %></strong>
        </div>
        <div class="care-action-stat">
            <span>Next Recommended Watering</span>
            <strong style="color:var(--green);"><%= NextWateringDisplay %></strong>
        </div>
    </div>
    <div class="care-action-btns">
        <asp:LinkButton ID="btnLogWatering" runat="server" CssClass="btn btn-primary btn-sm" OnClick="btnLogWatering_Click">
            <span class="ico">💧</span> Mark as Watered
        </asp:LinkButton>
        <asp:LinkButton ID="btnSetReminder" runat="server" CssClass="btn btn-outline btn-sm" OnClick="btnSetReminder_Click">
            <span class="ico">🔔</span> Set Reminder
        </asp:LinkButton>
        <button type="button" class="btn btn-white btn-sm" onclick="window.print();">
            <span class="ico">🖨️</span> Print PDF Guide
        </button>
        <a href="ScanPlant.aspx" class="btn btn-soft btn-sm">
            <span class="ico">📷</span> Health Scan
        </a>
    </div>
</div>

<!-- Care Essentials Grid (6 Core Horticultural Pillars) -->
<div class="section-head">
    <h2 class="section-title">Essential Care Pillars</h2>
    <span class="page-sub">Customized instructions for optimal growth</span>
</div>
<div class="guide-grid">
    <asp:Repeater ID="rptCareGrid" runat="server">
        <ItemTemplate>
            <div class="guide-card">
                <div>
                    <div style="display:flex; justify-content:space-between; align-items:center;">
                        <span class="tile-icon" style="margin:0;"><%# Eval("Icon") %></span>
                        <span class="guide-card-tag"><%# Eval("CategoryTag") %></span>
                    </div>
                    <div class="guide-card-title"><%# Eval("Title") %></div>
                    <div class="guide-card-highlight"><%# Eval("Highlight") %></div>
                    <p class="guide-card-desc"><%# Eval("Description") %></p>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<!-- Master Gardener Pro Tips -->
<div class="tip-box">
    <h4><span class="ico">💡</span> Master Gardener Pro Tips for <%= CurrentPlant.Name %></h4>
    <ol>
        <asp:Repeater ID="rptProTips" runat="server">
            <ItemTemplate>
                <li><%# Container.DataItem %></li>
            </ItemTemplate>
        </asp:Repeater>
    </ol>
</div>

<!-- Essential Quick Care Checklist -->
<div class="section-head" style="margin-top:20px;">
    <h2 class="section-title">Routine Care Checklist</h2>
</div>
<div class="card card-pad" style="margin-bottom:20px;">
    <ul class="check-list" style="margin:0;">
        <asp:Repeater ID="rptChecklist" runat="server">
            <ItemTemplate>
                <li>
                    <span class="ico">✅</span>
                    <span><%# Container.DataItem %></span>
                </li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</div>

<!-- Troubleshooting Guide -->
<div class="section-head">
    <h2 class="section-title">Common Issues &amp; Troubleshooting</h2>
    <span class="page-sub">Recognize symptoms early and apply quick remedies</span>
</div>
<div class="trouble-list" style="margin-bottom:22px;">
    <asp:Repeater ID="rptTroubleshooting" runat="server">
        <ItemTemplate>
            <div class="trouble-card">
                <div class="trouble-left">
                    <div class="trouble-symptom">⚠️ <%# Eval("Symptom") %></div>
                    <div class="trouble-cause"><strong>Likely Cause:</strong> <%# Eval("Cause") %></div>
                    <div class="trouble-sol"><strong>Remedy:</strong> <%# Eval("Solution") %></div>
                </div>
                <div>
                    <span class='<%# Eval("SeverityBadgeClass") %>'><%# Eval("Severity") %> Severity</span>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<!-- Seasonal Care Calendar -->
<div class="section-head">
    <h2 class="section-title">Four Seasons Care Routine</h2>
    <span class="page-sub">Adapting care to climatic shifts throughout the year</span>
</div>
<div class="tile-grid cols-4" style="margin-bottom:26px;">
    <asp:Repeater ID="rptSeasonalCare" runat="server">
        <ItemTemplate>
            <div class="seasonal-card">
                <div class="seasonal-header">
                    <span class="ico"><%# Eval("Icon") %></span>
                    <span><%# Eval("Season") %></span>
                </div>
                <div class="seasonal-summary"><%# Eval("Summary") %></div>
                <div class="seasonal-desc"><%# Eval("ActionItem") %></div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>

<!-- Bottom Navigation Actions -->
<div class="btn-row no-print" style="margin-top:16px;">
    <a href='PlantDetails.aspx?plant=<%= Server.UrlEncode(CurrentPlant.Name) %>' class="btn btn-outline">
        &larr; View Plant Overview
    </a>
    <a href="PlantGuides.aspx" class="btn btn-outline">
        Browse All Guides
    </a>
    <a href="ScanPlant.aspx" class="btn btn-primary">
        <span class="ico">📷</span> Scan for Diseases
    </a>
</div>

</asp:Content>
