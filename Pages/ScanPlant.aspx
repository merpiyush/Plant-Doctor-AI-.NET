<%@ Page Title="Scan Plant" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ScanPlant.aspx.cs" Inherits="PlantDoctorAI.Pages.ScanPlant" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="page-head">
    <h1 class="page-title">Scan Plant</h1>
    <p class="page-sub">Take a photo of your leaf or select an image from your gallery for AI health diagnostics.</p>
</div>

<asp:Label ID="lblAlert" runat="server" Visible="false" />

<div class="scan-wrap">
    <div class="viewfinder">
        <div class="viewfinder-inner">
            <span class="ico ico-xl" id="viewfinderIcon">🌿</span>
            <div id="viewfinderText" style="font-size:14px; font-weight:500;">Place the plant leaf inside the frame</div>
            <div id="fileNameDisplay" style="font-size:13px; font-weight:600; color:var(--green); margin-top:6px;"></div>
        </div>
    </div>

    <div class="scan-hints">
        <span class="hint-chip"><span class="ico">☀️</span> Good lighting</span>
        <span class="hint-chip"><span class="ico">🎯</span> Focus on leaf</span>
        <span class="hint-chip"><span class="ico">✅</span> Keep steady</span>
    </div>

    <!-- Hidden file upload triggered by Gallery button or tap -->
    <asp:FileUpload ID="fileUpload" runat="server" style="display:none;" onchange="handleFileSelected(this);" accept="image/*" />

    <div style="max-width:360px; margin:16px auto 0; text-align:left;">
        <label style="font-size:13px; font-weight:600; color:var(--text-soft); display:block; margin-bottom:4px;">Select Plant Species:</label>
        <asp:DropDownList ID="ddlPlant" runat="server" CssClass="pd-input" style="margin-bottom:12px; font-weight:600;" />

        <label style="font-size:13px; font-weight:600; color:var(--text-soft); display:block; margin-bottom:4px;">Diagnostic Mode:</label>
        <asp:DropDownList ID="ddlCondition" runat="server" CssClass="pd-input" style="margin-bottom:16px;">
            <asp:ListItem Text="Auto AI Diagnosis (Gemini Model)" Value="Auto" />
            <asp:ListItem Text="Healthy Foliage (98% Health Score)" Value="Healthy" />
            <asp:ListItem Text="Needs Attention (Early Leaf Spot, 74%)" Value="Needs Attention" />
            <asp:ListItem Text="Diseased Leaf (Black Spot Fungus, 52%)" Value="Diseased" />
        </asp:DropDownList>
    </div>

    <div class="scan-controls" style="margin-top:10px;">
        <button type="button" class="round-btn" onclick="document.getElementById('<%= fileUpload.ClientID %>').click();" title="Choose from Gallery">
            <span class="ico">🖼️</span>
        </button>
        <asp:LinkButton ID="btnQuickScan" runat="server" CssClass="round-btn round-btn-main" OnClick="btnScanNow_Click" title="Analyze Now">
            <span class="ico ico-lg">📷</span>
        </asp:LinkButton>
        <a href="ScanHistory.aspx" class="round-btn" title="Scan History">
            <span class="ico">📜</span>
        </a>
    </div>

    <div style="max-width:360px; margin:18px auto 0;">
        <asp:Button ID="btnScanNow" runat="server" Text="Analyze Leaf Now" CssClass="btn btn-primary btn-block btn-lg" OnClick="btnScanNow_Click" />
    </div>

    <p class="page-sub" style="text-align:center; margin-top:14px;">
        Scans are saved directly to your account history in MySQL.
    </p>
</div>

<script>
    function handleFileSelected(input) {
        if (input.files && input.files[0]) {
            var fileName = input.files[0].name;
            var display = document.getElementById('fileNameDisplay');
            if (display) {
                display.textContent = 'Selected: ' + fileName;
            }
            var text = document.getElementById('viewfinderText');
            if (text) {
                text.textContent = 'Photo ready for diagnosis';
            }
        }
    }
</script>
</asp:Content>
