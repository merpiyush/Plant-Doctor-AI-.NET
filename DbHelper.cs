using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace PlantDoctorAI
{
    /// <summary>
    /// Centralized MySQL Database Helper for Plant Doctor AI.
    /// Reads connection settings from Web.config (ConnectionStrings.config) or environment variables.
    /// Provides reusable ADO.NET helpers, SHA-256 password hashing, and authentication services.
    /// </summary>
    public static class DbHelper
    {
        private static string _connectionString;

        /// <summary>
        /// Central connection variable accessible across all files in the project.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    var setting = ConfigurationManager.ConnectionStrings["PlantDoctorDB"];
                    if (setting != null && !string.IsNullOrEmpty(setting.ConnectionString))
                    {
                        _connectionString = setting.ConnectionString;
                    }
                    else
                    {
                        string envConn = Environment.GetEnvironmentVariable("PLANT_DOCTOR_DB_CONNECTION");
                        if (!string.IsNullOrEmpty(envConn))
                        {
                            _connectionString = envConn;
                        }
                        else
                        {
                            throw new ConfigurationErrorsException(
                                "Database connection string 'PlantDoctorDB' is not configured. Copy ConnectionStrings.example.config to ConnectionStrings.config.");
                        }
                    }
                }
                return _connectionString;
            }
            set
            {
                _connectionString = value;
            }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static MySqlConnection GetOpenConnection()
        {
            MySqlConnection conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        // =====================================================================
        // CORE ADO.NET CRUD HELPERS
        // =====================================================================

        public static int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection con = GetOpenConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection con = GetOpenConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection con = GetOpenConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataRow ExecuteSingleRow(string query, params MySqlParameter[] parameters)
        {
            DataTable dt = ExecuteQuery(query, parameters);
            return (dt != null && dt.Rows.Count > 0) ? dt.Rows[0] : null;
        }

        // =====================================================================
        // PASSWORD HASHING (SHA-256 Base64 - standard secure password hashing)
        // =====================================================================

        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword)) return string.Empty;
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                return Convert.ToBase64String(bytes);
            }
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(enteredPassword) || string.IsNullOrEmpty(storedHash))
                return false;

            string computed = HashPassword(enteredPassword);
            return string.Equals(computed, storedHash, StringComparison.Ordinal);
        }

        // =====================================================================
        // USER AUTHENTICATION & MANAGEMENT (MySQL users table)
        // =====================================================================

        public static bool ValidateLogin(string email, string password, out int userId, out string fullName, out string errorMessage)
        {
            userId = 0;
            fullName = string.Empty;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter both email and password.";
                return false;
            }

            try
            {
                string query = "SELECT user_id, full_name, email, password_hash, is_active FROM users WHERE LOWER(email) = @email LIMIT 1";
                MySqlParameter pEmail = new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() };

                DataRow userRow = ExecuteSingleRow(query, pEmail);
                if (userRow == null)
                {
                    errorMessage = "No account found with this email address.";
                    return false;
                }

                if (userRow.Table.Columns.Contains("is_active") && userRow["is_active"] != DBNull.Value)
                {
                    bool isActive = Convert.ToBoolean(userRow["is_active"]);
                    if (!isActive)
                    {
                        errorMessage = "This account is inactive. Please contact support.";
                        return false;
                    }
                }

                string storedHash = userRow["password_hash"] != DBNull.Value ? userRow["password_hash"].ToString() : string.Empty;
                if (!VerifyPassword(password, storedHash))
                {
                    errorMessage = "Incorrect password. Please try again.";
                    return false;
                }

                userId = Convert.ToInt32(userRow["user_id"]);
                fullName = userRow["full_name"] != DBNull.Value ? userRow["full_name"].ToString() : "User";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Database connection error: " + ex.Message;
                return false;
            }
        }

        public static bool RegisterUser(string fullName, string email, string password, out int newUserId, out string errorMessage)
        {
            newUserId = 0;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "All fields are required.";
                return false;
            }

            try
            {
                if (UserExists(email))
                {
                    errorMessage = "This email is already registered. Please log in instead.";
                    return false;
                }

                string passwordHash = HashPassword(password);
                string query = @"INSERT INTO users (full_name, email, password_hash, is_active, created_at, updated_at) 
                                 VALUES (@name, @email, @pass, 1, NOW(), NOW()); 
                                 SELECT LAST_INSERT_ID();";

                MySqlParameter[] parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@name", MySqlDbType.VarChar) { Value = fullName.Trim() },
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() },
                    new MySqlParameter("@pass", MySqlDbType.VarChar) { Value = passwordHash }
                };

                object result = ExecuteScalar(query, parameters);
                if (result != null && result != DBNull.Value && int.TryParse(result.ToString(), out int id))
                {
                    newUserId = id;
                    return true;
                }

                return true;
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // Duplicate entry in MySQL
                {
                    errorMessage = "This email is already registered.";
                }
                else
                {
                    errorMessage = "MySQL database error: " + ex.Message;
                }
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Error: " + ex.Message;
                return false;
            }
        }

        public static bool UserExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string query = "SELECT COUNT(1) FROM users WHERE LOWER(email) = @email";
            MySqlParameter p = new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() };
            object count = ExecuteScalar(query, p);
            return count != null && count != DBNull.Value && Convert.ToInt32(count) > 0;
        }

        public static bool UpdateUserPassword(string email, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                errorMessage = "Email and new password are required.";
                return false;
            }

            try
            {
                string hash = HashPassword(newPassword);
                string query = "UPDATE users SET password_hash = @pass, updated_at = NOW() WHERE LOWER(email) = @email";
                MySqlParameter[] parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@pass", MySqlDbType.VarChar) { Value = hash },
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() }
                };

                int rows = ExecuteNonQuery(query, parameters);
                if (rows > 0) return true;

                errorMessage = "Account not found.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public static bool ChangeUserPassword(string email, string currentPassword, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateLogin(email, currentPassword, out _, out _, out errorMessage))
            {
                errorMessage = "Current password is incorrect.";
                return false;
            }

            return UpdateUserPassword(email, newPassword, out errorMessage);
        }

        public static bool UpdateUserProfile(int userId, string fullName, string newEmail, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                // Check if email taken by another user
                string checkQuery = "SELECT user_id FROM users WHERE LOWER(email) = @email LIMIT 1";
                DataRow existing = ExecuteSingleRow(checkQuery, new MySqlParameter("@email", MySqlDbType.VarChar) { Value = newEmail.Trim().ToLower() });

                if (existing != null)
                {
                    int existingId = Convert.ToInt32(existing["user_id"]);
                    if (existingId != userId)
                    {
                        errorMessage = "This email is already in use by another account.";
                        return false;
                    }
                }

                string updateQuery = "UPDATE users SET full_name = @name, email = @email, updated_at = NOW() WHERE user_id = @uid";
                MySqlParameter[] parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@name", MySqlDbType.VarChar) { Value = fullName.Trim() },
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = newEmail.Trim().ToLower() },
                    new MySqlParameter("@uid", MySqlDbType.Int32) { Value = userId }
                };

                int rows = ExecuteNonQuery(updateQuery, parameters);
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        // =====================================================================
        // PASSWORD RESET CODE FLOW (MySQL password_reset_codes table)
        // =====================================================================

        public static bool CreatePasswordResetCode(string email, out string generatedCode, out string errorMessage)
        {
            generatedCode = string.Empty;
            errorMessage = string.Empty;

            if (!UserExists(email))
            {
                errorMessage = "No account found with this email.";
                return false;
            }

            try
            {
                Random rnd = new Random();
                generatedCode = rnd.Next(100000, 999999).ToString();

                // Invalidate old codes
                string invalidate = "UPDATE password_reset_codes SET is_used = 1 WHERE LOWER(email) = @email AND is_used = 0";
                ExecuteNonQuery(invalidate, new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() });

                // Insert new code valid for 15 minutes
                string insert = "INSERT INTO password_reset_codes (email, code, expiry_time, is_used) VALUES (@email, @code, DATE_ADD(NOW(), INTERVAL 15 MINUTE), 0)";
                MySqlParameter[] p = new MySqlParameter[]
                {
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() },
                    new MySqlParameter("@code", MySqlDbType.VarChar) { Value = generatedCode }
                };

                ExecuteNonQuery(insert, p);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public static bool VerifyPasswordResetCode(string email, string code, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                string query = @"SELECT id FROM password_reset_codes 
                                 WHERE LOWER(email) = @email AND code = @code AND is_used = 0 AND expiry_time > NOW()
                                 ORDER BY id DESC LIMIT 1";

                MySqlParameter[] p = new MySqlParameter[]
                {
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() },
                    new MySqlParameter("@code", MySqlDbType.VarChar) { Value = code.Trim() }
                };

                DataRow row = ExecuteSingleRow(query, p);
                if (row != null)
                {
                    return true;
                }

                errorMessage = "Invalid or expired verification code.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public static bool ResetPasswordWithCode(string email, string code, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!VerifyPasswordResetCode(email, code, out errorMessage))
            {
                return false;
            }

            if (!UpdateUserPassword(email, newPassword, out errorMessage))
            {
                return false;
            }

            try
            {
                string markUsed = "UPDATE password_reset_codes SET is_used = 1 WHERE LOWER(email) = @email AND code = @code";
                ExecuteNonQuery(markUsed,
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = email.Trim().ToLower() },
                    new MySqlParameter("@code", MySqlDbType.VarChar) { Value = code.Trim() });
            }
            catch { }

            return true;
        }

        // =====================================================================
        // PLANT CARE & GUIDES DATABASE METHODS
        // =====================================================================

        /// <summary>
        /// Retrieves active plants from MySQL, optionally filtered by category name and search keyword.
        /// </summary>
        public static DataTable GetPlants(string category = null, string searchTerm = null)
        {
            var parameters = new List<MySqlParameter>();
            string query = @"SELECT p.plant_id, p.category_id, IFNULL(c.category_name, 'General') AS category_name, 
                                    p.common_name, p.scientific_name, p.description, p.image_url, 
                                    p.difficulty_level, p.is_popular,
                                    g.watering_frequency, g.sunlight_requirement, g.temperature_min_c, 
                                    g.temperature_max_c, g.humidity_min_percent, g.humidity_max_percent
                             FROM plants p
                             LEFT JOIN plant_categories c ON p.category_id = c.category_id
                             LEFT JOIN plant_care_guides g ON p.plant_id = g.plant_id
                             WHERE p.is_active = 1 ";

            if (!string.IsNullOrEmpty(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND c.category_name = @category ";
                parameters.Add(new MySqlParameter("@category", MySqlDbType.VarChar) { Value = category });
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " AND (p.common_name LIKE @search OR p.scientific_name LIKE @search OR p.description LIKE @search) ";
                parameters.Add(new MySqlParameter("@search", MySqlDbType.VarChar) { Value = "%" + searchTerm.Trim() + "%" });
            }

            query += " ORDER BY p.common_name ASC ";

            return ExecuteQuery(query, parameters.ToArray());
        }

        /// <summary>
        /// Retrieves a single plant with its complete care guide by name, slug, or ID.
        /// </summary>
        public static DataRow GetPlantDetails(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier)) return null;
            identifier = identifier.Trim();

            string query = @"SELECT p.plant_id, p.category_id, IFNULL(c.category_name, 'General') AS category_name, 
                                    p.common_name, p.scientific_name, p.description, p.image_url, 
                                    p.difficulty_level, p.is_popular,
                                    g.watering_frequency, g.sunlight_requirement, g.temperature_min_c, 
                                    g.temperature_max_c, g.humidity_min_percent, g.humidity_max_percent,
                                    g.soil_composition, g.fertilizer_guidance, g.pruning_guidance, 
                                    g.propagation_guidance, g.general_tips
                             FROM plants p
                             LEFT JOIN plant_categories c ON p.category_id = c.category_id
                             LEFT JOIN plant_care_guides g ON p.plant_id = g.plant_id
                             WHERE p.is_active = 1 
                               AND (p.common_name = @id 
                                    OR p.scientific_name = @id 
                                    OR CAST(p.plant_id AS CHAR) = @id
                                    OR LOWER(REPLACE(p.common_name, ' ', '-')) = LOWER(@id))
                             LIMIT 1";

            return ExecuteSingleRow(query, new MySqlParameter("@id", MySqlDbType.VarChar) { Value = identifier });
        }

        /// <summary>
        /// Fetches known common diseases, symptoms, causes, and treatments for a plant.
        /// </summary>
        public static DataTable GetPlantConditions(long plantId)
        {
            string query = @"SELECT condition_id, plant_id, condition_name, symptoms, likely_cause, 
                                    recommended_treatment, severity
                             FROM plant_conditions
                             WHERE plant_id = @plantId OR plant_id IS NULL
                             ORDER BY condition_id ASC";

            return ExecuteQuery(query, new MySqlParameter("@plantId", MySqlDbType.Int64) { Value = plantId });
        }

        /// <summary>
        /// Fetches care checklist items for a plant ordered by display_order.
        /// </summary>
        public static DataTable GetPlantChecklist(long plantId)
        {
            string query = @"SELECT checklist_item_id, plant_id, item_text, display_order
                             FROM care_checklist_items
                             WHERE plant_id = @plantId AND is_active = 1
                             ORDER BY display_order ASC";

            return ExecuteQuery(query, new MySqlParameter("@plantId", MySqlDbType.Int64) { Value = plantId });
        }

        /// <summary>
        /// Fetches seasonal advice for a plant (Spring, Summer, Autumn, Winter).
        /// </summary>
        public static DataTable GetPlantSeasonalCare(long plantId)
        {
            string query = @"SELECT seasonal_care_id, plant_id, season, title, care_instructions
                             FROM seasonal_care
                             WHERE plant_id = @plantId
                             ORDER BY FIELD(season, 'Spring', 'Summer', 'Autumn', 'Winter')";

            return ExecuteQuery(query, new MySqlParameter("@plantId", MySqlDbType.Int64) { Value = plantId });
        }

        // =====================================================================
        // SCAN HISTORY & RESULTS DATABASE METHODS
        // =====================================================================

        /// <summary>
        /// Saves a plant scan and its AI diagnostic outcome into MySQL plant_scans & scan_results tables.
        /// </summary>
        public static bool SavePlantScan(long userId, string plantName, string imageUrl, string originalFileName,
            string mimeType, long sizeBytes, string source, string healthStatus, decimal confidenceScore,
            string symptoms, string summary, string treatment, out long scanId, out string errorMessage)
        {
            scanId = 0;
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = GetOpenConnection())
                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Resolve optional plant_id
                        object plantIdObj = DBNull.Value;
                        if (!string.IsNullOrEmpty(plantName))
                        {
                            using (MySqlCommand cmdFind = new MySqlCommand(
                                "SELECT plant_id FROM plants WHERE common_name = @name LIMIT 1", conn, trans))
                            {
                                cmdFind.Parameters.AddWithValue("@name", plantName.Trim());
                                object pid = cmdFind.ExecuteScalar();
                                if (pid != null && pid != DBNull.Value)
                                {
                                    plantIdObj = Convert.ToInt64(pid);
                                }
                            }
                        }

                        // 2. Insert into plant_scans
                        string insertScan = @"INSERT INTO plant_scans 
                            (user_id, plant_id, uploaded_plant_name, image_url, original_file_name, 
                             image_mime_type, image_size_bytes, image_source, scan_status, scanned_at)
                            VALUES 
                            (@userId, @plantId, @plantName, @imageUrl, @origFile, @mime, @size, @source, 'Completed', NOW());
                            SELECT LAST_INSERT_ID();";

                        using (MySqlCommand cmdScan = new MySqlCommand(insertScan, conn, trans))
                        {
                            cmdScan.Parameters.AddWithValue("@userId", userId);
                            cmdScan.Parameters.AddWithValue("@plantId", plantIdObj);
                            cmdScan.Parameters.AddWithValue("@plantName", (object)plantName ?? DBNull.Value);
                            cmdScan.Parameters.AddWithValue("@imageUrl", (object)imageUrl ?? "../Assets/Images/plants/rose.svg");
                            cmdScan.Parameters.AddWithValue("@origFile", (object)originalFileName ?? "scan_image.jpg");
                            cmdScan.Parameters.AddWithValue("@mime", (object)mimeType ?? "image/jpeg");
                            cmdScan.Parameters.AddWithValue("@size", sizeBytes > 0 ? (object)sizeBytes : 250000);
                            cmdScan.Parameters.AddWithValue("@source", (object)source ?? "Camera");

                            object newId = cmdScan.ExecuteScalar();
                            scanId = Convert.ToInt64(newId);
                        }

                        // 3. Insert into scan_results
                        string insertResult = @"INSERT INTO scan_results 
                            (scan_id, identified_plant_name, health_status, health_score, confidence_score, 
                             ai_summary, symptoms, general_care_advice, treatment_advice, gemini_model, analyzed_at)
                            VALUES 
                            (@scanId, @plantName, @healthStatus, @healthScore, @confidence, 
                             @summary, @symptoms, @generalAdvice, @treatment, 'gemini-1.5-flash', NOW());";

                        using (MySqlCommand cmdRes = new MySqlCommand(insertResult, conn, trans))
                        {
                            decimal healthScore = healthStatus == "Healthy" ? 98.0m : (healthStatus == "Needs Attention" ? 75.0m : 50.0m);
                            cmdRes.Parameters.AddWithValue("@scanId", scanId);
                            cmdRes.Parameters.AddWithValue("@plantName", (object)plantName ?? "Plant");
                            cmdRes.Parameters.AddWithValue("@healthStatus", healthStatus);
                            cmdRes.Parameters.AddWithValue("@healthScore", healthScore);
                            cmdRes.Parameters.AddWithValue("@confidence", confidenceScore > 0 ? confidenceScore : 95.0m);
                            cmdRes.Parameters.AddWithValue("@summary", (object)summary ?? "Diagnosis completed successfully.");
                            cmdRes.Parameters.AddWithValue("@symptoms", (object)symptoms ?? (healthStatus == "Healthy" ? "None. Vibrant foliage." : "Foliar spotting observed."));
                            cmdRes.Parameters.AddWithValue("@generalAdvice", "Maintain proper watering and provide adequate sunlight.");
                            cmdRes.Parameters.AddWithValue("@treatment", (object)treatment ?? (healthStatus == "Healthy" ? "Continue regular watering and care." : "Remove infected leaves and apply organic fungicide."));

                            cmdRes.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch (Exception exInner)
                    {
                        trans.Rollback();
                        errorMessage = "Transaction error: " + exInner.Message;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Database connection error: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Retrieves all scans and diagnosis results for a given user, with optional status filtering.
        /// </summary>
        public static DataTable GetUserScans(long userId, string statusFilter = null)
        {
            var parameters = new List<MySqlParameter>();
            parameters.Add(new MySqlParameter("@userId", MySqlDbType.Int64) { Value = userId });

            string query = @"SELECT s.scan_id, s.user_id, s.plant_id, s.uploaded_plant_name, 
                                    s.image_url, s.image_source, s.scanned_at,
                                    r.result_id, r.identified_plant_name, r.health_status, 
                                    r.health_score, r.confidence_score, r.ai_summary, 
                                    r.symptoms, r.general_care_advice, r.treatment_advice
                             FROM plant_scans s
                             LEFT JOIN scan_results r ON s.scan_id = r.scan_id
                             WHERE s.user_id = @userId ";

            if (!string.IsNullOrEmpty(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                if (statusFilter.Equals("Healthy", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND r.health_status = 'Healthy' ";
                }
                else if (statusFilter.Equals("Warning", StringComparison.OrdinalIgnoreCase) || statusFilter.Equals("Needs Attention", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND r.health_status = 'Needs Attention' ";
                }
                else if (statusFilter.Equals("Disease", StringComparison.OrdinalIgnoreCase) || statusFilter.Equals("Diseased", StringComparison.OrdinalIgnoreCase))
                {
                    query += " AND r.health_status = 'Diseased' ";
                }
            }

            query += " ORDER BY s.scanned_at DESC ";

            return ExecuteQuery(query, parameters.ToArray());
        }

        /// <summary>
        /// Retrieves a single scan result by scan_id.
        /// </summary>
        public static DataRow GetScanDetails(long scanId, long? userId = null)
        {
            var parameters = new List<MySqlParameter>();
            parameters.Add(new MySqlParameter("@scanId", MySqlDbType.Int64) { Value = scanId });

            string query = @"SELECT s.scan_id, s.user_id, s.plant_id, s.uploaded_plant_name, 
                                    s.image_url, s.image_source, s.scanned_at,
                                    r.result_id, r.identified_plant_name, r.health_status, 
                                    r.health_score, r.confidence_score, r.ai_summary, 
                                    r.symptoms, r.general_care_advice, r.treatment_advice
                             FROM plant_scans s
                             LEFT JOIN scan_results r ON s.scan_id = r.scan_id
                             WHERE s.scan_id = @scanId ";

            if (userId.HasValue)
            {
                query += " AND s.user_id = @userId ";
                parameters.Add(new MySqlParameter("@userId", MySqlDbType.Int64) { Value = userId.Value });
            }

            return ExecuteSingleRow(query, parameters.ToArray());
        }

        // =====================================================================
        // HELP & SUPPORT DATABASE METHODS
        // =====================================================================

        /// <summary>
        /// Stores customer support inquiry in MySQL support_messages table.
        /// </summary>
        public static bool SaveSupportMessage(long? userId, string senderName, string senderEmail, 
            string subject, string message, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                string query = @"INSERT INTO support_messages 
                    (user_id, sender_name, sender_email, subject, message, status, created_at)
                    VALUES 
                    (@userId, @name, @email, @subject, @message, 'Open', NOW());";

                MySqlParameter[] p = new MySqlParameter[]
                {
                    new MySqlParameter("@userId", MySqlDbType.Int64) { Value = (object)userId ?? DBNull.Value },
                    new MySqlParameter("@name", MySqlDbType.VarChar) { Value = senderName.Trim() },
                    new MySqlParameter("@email", MySqlDbType.VarChar) { Value = senderEmail.Trim().ToLower() },
                    new MySqlParameter("@subject", MySqlDbType.VarChar) { Value = string.IsNullOrWhiteSpace(subject) ? "General Support Inquiry" : subject.Trim() },
                    new MySqlParameter("@message", MySqlDbType.Text) { Value = message.Trim() }
                };

                int rows = ExecuteNonQuery(query, p);
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }
    }
}
