PLANT DOCTOR AI  -  ASP.NET Web Forms (.NET Framework 4.7.2)

SETUP & RUN
 1. Copy ConnectionStrings.example.config to ConnectionStrings.config and configure your local MySQL server, database name, and user credentials.
    (ConnectionStrings.config is ignored by .gitignore to protect database names and secrets.)
 2. Open App_Data/Database.sql, set your database name, and execute it in phpMyAdmin / MySQL.
 3. Open PlantDoctorAI.sln in Visual Studio and press F5. Start page: Pages/Splash.aspx.

FOLDERS
 (root)          Auth.Master, Site.Master, Web.config, ConnectionStrings.example.config, DbHelper.cs
 Pages/          all 19 Web Forms (.aspx + .aspx.cs)
 Css/            Site.css
 Assets/Images/  plants/*.svg
 Assets/Uploads/ user uploaded scan photos (git-ignored)
 Lib/            MySql.Data.dll
 App_Data/       Database.sql

KEY MODULES
 Authentication & Security : Pages/CreateAccount.aspx.cs, Login.aspx.cs, ForgotPassword.aspx.cs, VerifyCode.aspx.cs, ResetPassword.aspx.cs
 Profile & Session State   : Pages/Profile.aspx, EditProfile.aspx.cs, ChangePassword.aspx.cs, Site.Master
 Plant Care & OOP          : Pages/PlantGuides.aspx.cs, PlantDetails.aspx.cs, CareGuide.aspx.cs
 AI Scan & History         : Pages/ScanPlant.aspx.cs, Analyzing.aspx, HealthyResult.aspx, DiseaseResult.aspx, ScanHistory.aspx.cs
 Support & Feedback        : Pages/HelpSupport.aspx.cs
