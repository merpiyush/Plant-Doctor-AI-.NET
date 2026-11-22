<%@ Page Title="Plant Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PlantDetails.aspx.cs" Inherits="PlantDoctorAI.Pages.PlantDetails" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<a href="PlantGuides.aspx" class="back-btn" title="Back">&larr;</a>

<div class="plant-hero">
    <img src="<%= Plant.Image %>" alt="<%= Plant.Name %>" />
    <div class="plant-hero-text">
        <h2><%= Plant.Name %></h2>
        <span><%= Plant.Latin %></span>
    </div>
    <span class="plant-hero-badge"><%= Plant.Category %> &bull; <%= Plant.Difficulty %></span>
</div>

<p class="plant-desc"><%= Plant.Description %></p>

<div class="tile-grid cols-4">
    <div class="tile"><div class="tile-icon"><span class="ico">💧</span></div><div class="tile-value"><%= Plant.WaterFrequency %></div><div class="tile-label">Watering</div></div>
    <div class="tile"><div class="tile-icon"><span class="ico">☀️</span></div><div class="tile-value"><%= Plant.SunlightRequirement %></div><div class="tile-label">Sunlight</div></div>
    <div class="tile"><div class="tile-icon"><span class="ico">🌡️</span></div><div class="tile-value"><%= Plant.TemperatureRange %></div><div class="tile-label">Temperature</div></div>
    <div class="tile"><div class="tile-icon"><span class="ico">💦</span></div><div class="tile-value"><%= Plant.HumidityRequirement %></div><div class="tile-label">Humidity</div></div>
</div>

<h2 class="section-title" style="margin-bottom:10px">Quick care tips</h2>
<div class="card card-pad" style="margin-bottom:18px">
    <ul class="check-list" style="margin:0">
        <% foreach (var tip in Plant.GetChecklist()) { %>
            <li><span class="ico">✅</span><span><%= tip %></span></li>
        <% } %>
    </ul>
</div>

<h2 class="section-title" style="margin-bottom:10px">Common conditions &amp; troubleshooting</h2>
<div class="tags" style="margin-bottom:20px;">
    <% foreach (var item in Plant.GetTroubleshooting()) { %>
        <span class="tag"><%= item.Symptom %></span>
    <% } %>
</div>

<div style="display:flex; gap:12px; margin-top:20px;">
    <a href='CareGuide.aspx?plant=<%= Server.UrlEncode(Plant.Name) %>' class="btn btn-primary btn-block btn-lg" style="flex:2;">View Full Care Guide</a>
    <a href='ScanPlant.aspx?plant=<%= Server.UrlEncode(Plant.Name) %>' class="btn btn-outline btn-lg" style="flex:1;"><span class="ico">📷</span> Health Scan</a>
</div>
</asp:Content>
