-- =============================================================================
-- Plant Doctor AI - MySQL Schema Creation Script
-- Replace `your_database_name` with your local schema name before executing.
-- =============================================================================

CREATE DATABASE IF NOT EXISTS `your_database_name` 
    CHARACTER SET utf8mb4 
    COLLATE utf8mb4_unicode_ci;

USE `your_database_name`;

-- 1. USERS TABLE
CREATE TABLE IF NOT EXISTS `users` (
    `user_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `full_name` VARCHAR(120) NOT NULL,
    `email` VARCHAR(255) NOT NULL UNIQUE,
    `password_hash` VARCHAR(255) NOT NULL,
    `profile_image_url` VARCHAR(500) NULL,
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    `email_verified_at` DATETIME NULL,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. PASSWORD RESET CODES TABLE
CREATE TABLE IF NOT EXISTS `password_reset_codes` (
    `id` INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `email` VARCHAR(255) NOT NULL,
    `code` VARCHAR(10) NOT NULL,
    `expiry_time` DATETIME NOT NULL,
    `is_used` TINYINT(1) NOT NULL DEFAULT 0,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX `idx_email_code` (`email`, `code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. PLANT CATEGORIES TABLE
CREATE TABLE IF NOT EXISTS `plant_categories` (
    `category_id` INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `category_name` VARCHAR(80) NOT NULL UNIQUE,
    `description` VARCHAR(500) NULL,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. PLANTS TABLE
CREATE TABLE IF NOT EXISTS `plants` (
    `plant_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `category_id` INT UNSIGNED NULL,
    `common_name` VARCHAR(120) NOT NULL,
    `scientific_name` VARCHAR(180) NULL,
    `description` TEXT NULL,
    `image_url` VARCHAR(500) NULL,
    `difficulty_level` ENUM('Easy', 'Moderate', 'Difficult') NULL,
    `is_popular` TINYINT(1) NOT NULL DEFAULT 0,
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX `idx_common_name` (`common_name`),
    INDEX `idx_is_popular` (`is_popular`),
    FOREIGN KEY (`category_id`) REFERENCES `plant_categories`(`category_id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. PLANT CARE GUIDES TABLE
CREATE TABLE IF NOT EXISTS `plant_care_guides` (
    `guide_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `plant_id` BIGINT UNSIGNED NOT NULL UNIQUE,
    `watering_frequency` VARCHAR(180) NULL,
    `sunlight_requirement` VARCHAR(180) NULL,
    `temperature_min_c` DECIMAL(5,2) NULL,
    `temperature_max_c` DECIMAL(5,2) NULL,
    `humidity_min_percent` DECIMAL(5,2) NULL,
    `humidity_max_percent` DECIMAL(5,2) NULL,
    `soil_composition` TEXT NULL,
    `fertilizer_guidance` TEXT NULL,
    `pruning_guidance` TEXT NULL,
    `propagation_guidance` TEXT NULL,
    `general_tips` TEXT NULL,
    `last_reviewed_at` DATETIME NULL,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`plant_id`) REFERENCES `plants`(`plant_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 6. PLANT CONDITIONS & COMMON DISEASES TABLE
CREATE TABLE IF NOT EXISTS `plant_conditions` (
    `condition_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `plant_id` BIGINT UNSIGNED NULL,
    `condition_name` VARCHAR(160) NOT NULL,
    `symptoms` TEXT NULL,
    `likely_cause` TEXT NULL,
    `recommended_treatment` TEXT NULL,
    `severity` ENUM('Low', 'Moderate', 'High', 'Critical') NOT NULL DEFAULT 'Moderate',
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`plant_id`) REFERENCES `plants`(`plant_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 7. CARE CHECKLIST ITEMS TABLE
CREATE TABLE IF NOT EXISTS `care_checklist_items` (
    `checklist_item_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `plant_id` BIGINT UNSIGNED NOT NULL,
    `item_text` VARCHAR(500) NOT NULL,
    `display_order` SMALLINT UNSIGNED NOT NULL DEFAULT 1,
    `is_active` TINYINT(1) NOT NULL DEFAULT 1,
    FOREIGN KEY (`plant_id`) REFERENCES `plants`(`plant_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 8. SEASONAL CARE TABLE
CREATE TABLE IF NOT EXISTS `seasonal_care` (
    `seasonal_care_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `plant_id` BIGINT UNSIGNED NOT NULL,
    `season` ENUM('Spring', 'Summer', 'Autumn', 'Winter') NOT NULL,
    `title` VARCHAR(160) NULL,
    `care_instructions` TEXT NOT NULL,
    FOREIGN KEY (`plant_id`) REFERENCES `plants`(`plant_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 9. PLANT SCANS & DIAGNOSIS
CREATE TABLE IF NOT EXISTS `plant_scans` (
    `scan_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `user_id` BIGINT UNSIGNED NOT NULL,
    `plant_id` BIGINT UNSIGNED NULL,
    `uploaded_plant_name` VARCHAR(160) NULL,
    `image_url` VARCHAR(1000) NOT NULL,
    `original_file_name` VARCHAR(255) NULL,
    `image_mime_type` VARCHAR(100) NULL,
    `image_size_bytes` BIGINT UNSIGNED NULL,
    `image_source` ENUM('Camera', 'Gallery', 'Other') NOT NULL DEFAULT 'Other',
    `scan_status` ENUM('Pending', 'Processing', 'Completed', 'Failed') NOT NULL DEFAULT 'Pending',
    `scanned_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`user_id`) REFERENCES `users`(`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 10. SCAN RESULTS
CREATE TABLE IF NOT EXISTS `scan_results` (
    `result_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `scan_id` BIGINT UNSIGNED NOT NULL UNIQUE,
    `identified_plant_name` VARCHAR(160) NULL,
    `health_status` ENUM('Healthy', 'Needs Attention', 'Diseased', 'Unknown') NOT NULL DEFAULT 'Unknown',
    `health_score` DECIMAL(5,2) NULL,
    `confidence_score` DECIMAL(5,2) NULL,
    `ai_summary` TEXT NULL,
    `symptoms` TEXT NULL,
    `general_care_advice` TEXT NULL,
    `watering_advice` TEXT NULL,
    `sunlight_advice` TEXT NULL,
    `fertilizer_advice` TEXT NULL,
    `treatment_advice` TEXT NULL,
    `prevention_advice` TEXT NULL,
    `gemini_model` VARCHAR(100) NULL,
    `prompt_version` VARCHAR(40) NULL,
    `raw_ai_response` JSON NULL,
    `analyzed_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`scan_id`) REFERENCES `plant_scans`(`scan_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 11. SUPPORT MESSAGES TABLE
CREATE TABLE IF NOT EXISTS `support_messages` (
    `support_message_id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `user_id` BIGINT UNSIGNED NULL,
    `sender_name` VARCHAR(120) NOT NULL,
    `sender_email` VARCHAR(255) NOT NULL,
    `subject` VARCHAR(200) NULL,
    `message` TEXT NOT NULL,
    `status` ENUM('Open', 'In Progress', 'Resolved', 'Closed') NOT NULL DEFAULT 'Open',
    `admin_reply` TEXT NULL,
    `replied_at` DATETIME NULL,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 12. SAMPLE SEED DATA (Register real accounts via Pages/CreateAccount.aspx)
INSERT IGNORE INTO `plant_categories` (`category_id`, `category_name`, `description`) VALUES
(1, 'Indoor', 'Plants commonly grown indoors'),
(2, 'Flowering', 'Plants grown for their flowers'),
(3, 'Succulents', 'Plants adapted to store water'),
(4, 'Herbs', 'Herbs and useful culinary plants');

-- Seed Plants
INSERT INTO `plants` (`plant_id`, `category_id`, `common_name`, `scientific_name`, `description`, `image_url`, `difficulty_level`, `is_popular`, `is_active`) VALUES
(1, 2, 'Hibiscus', 'Hibiscus rosa-sinensis', 'Tropical showstopper producing enormous, trumpet-shaped blossoms in vivid scarlet, pink, and yellow hues.', '../Assets/Images/plants/hibiscus.svg', 'Moderate', 1, 1),
(2, 2, 'Marigold', 'Tagetes erecta', 'Vibrant gold and orange blossoms that naturally repel garden pests while blooming profusely from spring through autumn.', '../Assets/Images/plants/marigold.svg', 'Easy', 1, 1),
(3, 2, 'Rose', 'Rosa rubiginosa', 'Timeless floral classic famed worldwide for rich romantic fragrance, velvety petals, and vibrant decorative blooms.', '../Assets/Images/plants/rose.svg', 'Moderate', 1, 1),
(4, 4, 'Basil', 'Ocimum basilicum', 'Sweet basil produces aromatic, tender green leaves indispensable in pesto, pasta, and fresh summer salads.', '../Assets/Images/plants/basil.svg', 'Easy', 1, 1),
(5, 4, 'Mint', 'Mentha spicata', 'Fast-growing, invigorating herb that thrives in containers, offering crisp spearmint leaves for cooling teas and culinary dishes.', '../Assets/Images/plants/mint.svg', 'Easy', 1, 1),
(6, 4, 'Tulsi', 'Ocimum tenuiflorum', 'Revered holy basil prized in Ayurveda for healing adaptogenic compounds, soothing herbal teas, and spiritual significance.', '../Assets/Images/plants/tulsi.svg', 'Easy', 1, 1),
(7, 4, 'Lavender', 'Lavandula angustifolia', 'Beloved Mediterranean herb famed for soothing purple flower spikes, fragrant essential oils, and drought resilience.', '../Assets/Images/plants/lavender.svg', 'Moderate', 1, 1),
(8, 1, 'Money Plant', 'Epipremnum aureum', 'Celebrated golden pothos with heart-shaped variegated leaves known for vigorous climbing habits and natural air purifying qualities.', '../Assets/Images/plants/money-plant.svg', 'Easy', 1, 1),
(9, 1, 'Peace Lily', 'Spathiphyllum wallisii', 'An elegant indoor favorite with glossy dark green leaves and pristine white spathes that cleans indoor air efficiently.', '../Assets/Images/plants/peace-lily.svg', 'Easy', 1, 1),
(10, 1, 'Snake Plant', 'Sansevieria trifasciata', 'Extremely resilient architectural houseplant with upright sword-like leaves that filters airborne toxins and oxygenates bedrooms at night.', '../Assets/Images/plants/snake-plant.svg', 'Easy', 1, 1),
(11, 3, 'Aloe Vera', 'Aloe barbadensis', 'Succulent powerhouse revered for cooling medicinal gel stored inside thick, serrated fleshy leaves.', '../Assets/Images/plants/aloe-vera.svg', 'Easy', 1, 1),
(12, 3, 'Jade Plant', 'Crassula ovata', 'A symbol of good luck and prosperity, this resilient succulent forms a thick tree-like trunk and jade-green fleshy leaves.', '../Assets/Images/plants/jade-plant.svg', 'Easy', 1, 1)
ON DUPLICATE KEY UPDATE 
    `category_id` = VALUES(`category_id`),
    `scientific_name` = VALUES(`scientific_name`),
    `description` = VALUES(`description`),
    `image_url` = VALUES(`image_url`),
    `difficulty_level` = VALUES(`difficulty_level`),
    `is_popular` = VALUES(`is_popular`),
    `is_active` = VALUES(`is_active`);

-- Seed Plant Care Guides
INSERT INTO `plant_care_guides` 
(`plant_id`, `watering_frequency`, `sunlight_requirement`, `temperature_min_c`, `temperature_max_c`, `humidity_min_percent`, `humidity_max_percent`, `soil_composition`, `fertilizer_guidance`, `pruning_guidance`, `propagation_guidance`, `general_tips`)
VALUES
(1, 'Daily in summer / every 2-3 days', 'Full direct sunlight (6+ hours)', 18.0, 32.0, 60.0, 75.0, 'Well-draining, rich slightly acidic loam (pH 6.0-6.8)', 'High potassium bloom booster every 2 weeks in summer', 'Pinch growing tips in spring to encourage bushy growth', 'Semi-hardwood stem cuttings in warm moist perlite', 'Needs regular hydration to support massive vibrant blossoms.'),
(2, 'Every 2-3 days', 'Full direct sunlight (6+ hours)', 18.0, 35.0, 40.0, 60.0, 'Moderately fertile, well-draining garden soil', 'Balanced 10-10-10 feed monthly during active flowering', 'Deadhead spent blossoms twice a week', 'Easily grown from seeds in spring or early monsoon', 'Excellent natural companion plant that deters nematodes and aphids.'),
(3, 'Every 2-3 days', 'Full direct sunlight (6+ hours)', 18.0, 24.0, 50.0, 70.0, 'Rich, loamy soil with aged compost (pH 6.0-6.5)', 'High-potassium rose food every 2 weeks during budding', 'Prune dead canes and spent flowers above 5-leaflet leaf', 'Hardwood or softwood stem cuttings in summer', 'Always water at ground level to avoid black spot on foliage.'),
(4, 'Every 2-3 days', 'Full sunlight (6-8 hours)', 20.0, 32.0, 40.0, 60.0, 'Moist, rich, well-aerated organic soil mix', 'Diluted liquid fish emulsion or balanced feed monthly', 'Pinch off flower buds immediately to prevent bitter leaves', 'Root stem cuttings in water within 7-10 days', 'Harvest early in the morning when essential oil concentrations peak.'),
(5, 'Every 1-2 days', 'Partial sun to filtered morning light', 15.0, 28.0, 50.0, 70.0, 'Rich, moist organic soil with good drainage', 'Light organic compost top-dressing once in spring', 'Trim regularly to keep compact and prevent wild spreading', 'Stem cuttings root in water within 5 days', 'Best grown in dedicated containers as runners spread aggressively.'),
(6, 'Daily morning watering', 'Direct bright morning sun (4-6 hours)', 20.0, 35.0, 50.0, 70.0, 'Well-draining sacred potting soil with vermicompost', 'Organic vermicompost or neem cake powder monthly', 'Pinch flower spikes (manjari) to maintain lush bushy foliage', 'Stem cuttings in moist perlite or sow fresh seeds', 'Protect from severe winter frost and cold north winds.'),
(7, 'Every 10-14 days', 'Full direct sunshine (6-8 hours)', 15.0, 30.0, 30.0, 45.0, 'Lean, sandy, alkaline fast-draining soil (pH 6.5-7.5)', 'Minimal feeder - avoid high nitrogen which stops flowering', 'Prune back by one third after summer flowering', 'Semi-ripe cuttings taken in late summer', 'Extremely sensitive to soggy roots; allow soil to dry completely.'),
(8, 'Every 7-10 days', 'Medium to bright indirect light', 18.0, 30.0, 45.0, 65.0, 'Peat-based potting mix with coco peat and perlite', 'Balanced liquid 20-20-20 monthly during spring & summer', 'Trim leggy vines to encourage bushy foliage', 'Single-node stem cuttings rooted directly in fresh water', 'Thrives in water vases or soil pots; let top 2 inches dry out.'),
(9, 'Every 5-7 days', 'Low to medium indirect light', 18.0, 27.0, 50.0, 70.0, 'Rich, peat-based potting soil that retains light moisture', 'Half-strength balanced houseplant fertilizer every 6 weeks', 'Remove faded flower stalks at soil level', 'Clump division during spring repotting', 'Drooping leaves act as an expressive natural thirst indicator.'),
(10, 'Every 2-3 weeks', 'Low, medium, or bright filtered light', 15.0, 30.0, 30.0, 50.0, 'Free-draining succulent or cactus mix with coarse pumice', 'Diluted 10-10-10 succulent feed once in spring and summer', 'Trim damaged leaves at soil level with sterile blades', 'Rhizome division or leaf cuttings in moist perlite', 'One of the most indestructible indoor plants; thrives on neglect.'),
(11, 'Every 2-3 weeks', 'Bright direct to indirect sunlight', 15.0, 28.0, 30.0, 45.0, 'Cactus & succulent mix amended with coarse horticultural sand', 'Low-nitrogen succulent food once in early spring', 'Remove dry, spent outer leaves at the base', 'Separate and pot offsets (pups) growing beside the mother plant', 'Soak deeply and let dry completely; never let water sit in leaf crown.'),
(12, 'Every 2-3 weeks', 'Bright sunlight with partial shade', 18.0, 24.0, 30.0, 50.0, 'Fast-draining potting soil with perlite and pumice grit', 'Half-strength balanced fertilizer once per month in growing season', 'Pinch branch tips to encourage a thick, bonsai-like canopy', 'Individual leaf cuttings or stem cuttings allowed to callus', 'Plump leaves indicate good hydration; wrinkly leaves mean plant needs water.')
ON DUPLICATE KEY UPDATE 
    `watering_frequency` = VALUES(`watering_frequency`),
    `sunlight_requirement` = VALUES(`sunlight_requirement`),
    `temperature_min_c` = VALUES(`temperature_min_c`),
    `temperature_max_c` = VALUES(`temperature_max_c`),
    `humidity_min_percent` = VALUES(`humidity_min_percent`),
    `humidity_max_percent` = VALUES(`humidity_max_percent`),
    `soil_composition` = VALUES(`soil_composition`),
    `fertilizer_guidance` = VALUES(`fertilizer_guidance`),
    `pruning_guidance` = VALUES(`pruning_guidance`),
    `propagation_guidance` = VALUES(`propagation_guidance`),
    `general_tips` = VALUES(`general_tips`);

-- Seed Checklist Items
INSERT IGNORE INTO `care_checklist_items` (`plant_id`, `item_text`, `display_order`) VALUES
(3, 'Check soil moisture 2 inches deep before watering', 1),
(3, 'Water early in the morning at the root base', 2),
(3, 'Deadhead faded blooms above a 5-leaflet stem', 3),
(3, 'Inspect foliage for black spots or aphids weekly', 4),
(10, 'Use a sturdy clay pot with clear bottom drainage', 1),
(10, 'Allow soil to dry out 100% between waterings', 2),
(10, 'Wipe leaves with a damp cloth monthly to clear dust', 3),
(10, 'Keep away from freezing drafts and air conditioners', 4),
(4, 'Ensure pot receives 6-8 hours of direct sunshine', 1),
(4, 'Water when top 1 inch of soil feels dry', 2),
(4, 'Pinch central top shoots to trigger bushy side growth', 3),
(4, 'Snip off any emerging flower buds promptly', 4),
(11, 'Place in brightest window sill or sunny balcony', 1),
(11, 'Water thoroughly until water drains from the base', 2),
(11, 'Never leave standing water in saucer tray', 3),
(11, 'Harvest outer mature leaves for soothing aloe gel', 4);

-- Seed Conditions
INSERT IGNORE INTO `plant_conditions` (`plant_id`, `condition_name`, `symptoms`, `likely_cause`, `recommended_treatment`, `severity`) VALUES
(3, 'Black Spot', 'Dark black and purple circular spots on upper leaf surfaces, yellowing halos', 'Diplocarpon rosae fungus caused by wet foliage and high humidity', 'Prune and discard infected leaves. Apply copper or neem fungicide weekly.', 'Moderate'),
(3, 'Powdery Mildew', 'White powdery talc-like fungal coating on young leaves and buds', 'Podosphaera pannosa fungal spores in warm, dry days and humid nights', 'Improve air circulation around bush. Spray with potassium bicarbonate solution.', 'Moderate'),
(10, 'Root Rot', 'Mushy, brown leaf bases with foul odor and collapsing stems', 'Overwatering and soggy poorly-draining soil', 'Unpot immediately, trim decayed black roots, repot in dry gritty mix and withhold water.', 'High'),
(10, 'Brown Leaf Tips', 'Dry, crispy brown margins at leaf tips', 'Inconsistent watering, fluoridated tap water, or dry indoor heat', 'Trim brown margins leaving a sliver of brown to avoid live tissue shock; use filtered water.', 'Low'),
(4, 'Fusarium Wilt', 'Sudden wilting of leaves, brown discolored vascular streaks on stem', 'Soil-borne fungal pathogen Fusarium oxysporum', 'Remove affected plants completely. Solarize soil before replanting.', 'High'),
(4, 'Aphid Infestation', 'Clusters of tiny green insects on leaf undersides, sticky honeydew', 'Dry warm conditions and tender young plant tissue', 'Blast foliage with sharp water jet and apply organic insecticidal soap.', 'Moderate'),
(11, 'Mushy Stem / Crown Rot', 'Water-logged, translucent, soft leaves collapsing at center', 'Overwatering or water trapped in center rosette', 'Stop watering immediately. Move to warm sunny spot; propagate healthy top if base is rotten.', 'Critical');

-- Seed Seasonal Care
INSERT IGNORE INTO `seasonal_care` (`plant_id`, `season`, `title`, `care_instructions`) VALUES
(3, 'Spring', 'Active Budding & New Shoots', 'Prune away winter-damaged canes and apply high-potassium rose fertilizer as new red buds emerge.'),
(3, 'Summer', 'Peak Floral Blooms', 'Water consistently during heatwaves at soil level; deadhead spent blossoms weekly for continuous flushes.'),
(3, 'Autumn', 'Hardening Off', 'Cease fertilizer applications and allow rose hips to form, preparing the bush for winter rest.'),
(3, 'Winter', 'Dormant Pruning', 'Protect root crown with 3 inches of organic mulch; perform major structural pruning in late winter.'),
(10, 'Spring', 'Growth Kickoff', 'Resume light monthly watering and wipe foliage with damp microfiber cloth.'),
(10, 'Summer', 'Warm Weather Endurance', 'Water every 10-14 days if kept outdoors; keep out of scorched direct noon sun.'),
(10, 'Autumn', 'Tapering Hydration', 'Space out watering to once every 3 weeks as day length shortens.'),
(10, 'Winter', 'Deep Dormancy', 'Water strictly once a month or less; ensure ambient room temperature stays above 12 C.');
