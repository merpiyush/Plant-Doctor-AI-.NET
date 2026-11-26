# 🌿 Plant Doctor AI

An ASP.NET Web Forms application (.NET Framework 4.7.2) backed by MySQL that helps users scan plants, view disease diagnoses, browse plant care guides, and manage their profile.

---

## 🛠 Tech Stack

| Part | Technology |
|------|-----------|
| Front end | ASP.NET Web Forms (`.aspx`), HTML, CSS |
| Back end | C# (.NET Framework 4.7.2) |
| Database | MySQL (via `MySql.Data.dll`) |
| Data access | Centralized ADO.NET (`DbHelper.cs`) with parameterized queries |
| IDE | Visual Studio |

---

## 🗄 Database Configuration (Secrets Excluded)

Database names, credentials, and connection strings are externalized in `ConnectionStrings.config` (ignored via `.gitignore`) so sensitive details are never pushed to GitHub.

### Setup Steps
1. Copy `ConnectionStrings.example.config` to `ConnectionStrings.config`.
2. Update `ConnectionStrings.config` with your local MySQL server, database name, username, and password:
   ```xml
   <connectionStrings>
     <add name="PlantDoctorDB"
          connectionString="Server=localhost;Port=3306;Database=YOUR_DATABASE_NAME;Uid=YOUR_DB_USER;Pwd=YOUR_DB_PASSWORD;"
          providerName="MySql.Data.MySqlClient" />
   </connectionStrings>
   ```
3. Run `App_Data/Database.sql` in your MySQL client / phpMyAdmin (after setting your schema name) to create tables and seed plant catalog data.

### Tables
1. **`users`**: User accounts with SHA-256 Base64 hashed passwords (`user_id`, `full_name`, `email`, `password_hash`, `is_active`, `created_at`, `updated_at`).
2. **`password_reset_codes`**: Time-bound verification codes for forgot-password reset (`id`, `email`, `code`, `expiry_time`, `is_used`, `created_at`).
3. **`plant_categories` & `plants`**: Plant catalog entries (`plant_id`, `category_id`, `common_name`, `scientific_name`, `description`, `image_url`, `difficulty_level`, `is_popular`, `is_active`).
4. **`plant_care_guides`**: Care specifications (`guide_id`, `plant_id`, `watering_frequency`, `sunlight_requirement`, `temperature_min_c`, `temperature_max_c`, `humidity_min_percent`, `humidity_max_percent`, `soil_composition`, `fertilizer_guidance`, `pruning_guidance`, `propagation_guidance`, `general_tips`).
5. **`plant_conditions`, `care_checklist_items`, `seasonal_care`**: Common diseases, quick care checklists, and seasonal instructions.
6. **`plant_scans` & `scan_results`**: Uploaded leaf scan history and AI diagnostic findings.
7. **`support_messages`**: Customer inquiries submitted from Help & Support.

### 🔐 Authentication & State Management
- **Password Security:** Passwords are stored exclusively as SHA-256 Base64 cryptographic hashes (`DbHelper.HashPassword()`).
- **Session State:** Standard ASP.NET session state (`Session["UserId"]`, `Session["UserName"]`, `Session["FullName"]`, `Session["Email"]`). No JWT required.
- **Logout:** Clears and abandons the session (`Session.Clear(); Session.Abandon();`) and redirects to `Login.aspx?logout=1`.

---

## 📁 Project Structure

```
PlantDoctorAI/
├── App_Data/Database.sql            # MySQL database schema script
├── Assets/Images/plants/            # Plant artwork (.svg)
├── Assets/Uploads/                  # Uploaded scan images (ignored in git)
├── Css/Site.css                     # Styling
├── Lib/MySql.Data.dll               # MySQL ADO.NET driver
├── Pages/                           # All 19 Web Forms (.aspx + .aspx.cs)
├── Auth.Master                      # Master page for auth screens
├── Site.Master                      # Main application shell
├── DbHelper.cs                      # Centralized database helper & auth methods
├── Web.config                       # App settings + external connectionStrings
├── ConnectionStrings.example.config # Safe template for database configuration
└── PlantDoctorAI.sln                # Visual Studio solution
```

---

## 📄 Pages

Splash, Login, Create Account, Forgot Password, Verify Code, Reset Password, Dashboard, Scan Plant, Analyzing, Healthy Result, Disease Result, Scan History, Plant Guides, Plant Details, Care Guide, Profile, Edit Profile, Change Password, Help & Support.
