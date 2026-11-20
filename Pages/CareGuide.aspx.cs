using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PlantDoctorAI.Pages
{
    // =========================================================================
    // OOP DOMAIN MODELS FOR PLANT CARE
    // =========================================================================

    public class CareInstruction
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string CategoryTag { get; set; }
        public string Highlight { get; set; }
        public string Description { get; set; }

        public CareInstruction(string title, string icon, string categoryTag, string highlight, string description)
        {
            Title = title;
            Icon = icon;
            CategoryTag = categoryTag;
            Highlight = highlight;
            Description = description;
        }
    }

    public class CareTroubleshooting
    {
        public string Symptom { get; set; }
        public string Cause { get; set; }
        public string Solution { get; set; }
        public string Severity { get; set; }

        public CareTroubleshooting(string symptom, string cause, string solution, string severity)
        {
            Symptom = symptom;
            Cause = cause;
            Solution = solution;
            Severity = severity;
        }

        public string SeverityBadgeClass
        {
            get
            {
                if (Severity == "Low") return "tag tag-green";
                if (Severity == "High") return "tag";
                return "tag"; // Moderate default
            }
        }
    }

    public class SeasonalAdvice
    {
        public string Season { get; set; }
        public string Icon { get; set; }
        public string Summary { get; set; }
        public string ActionItem { get; set; }

        public SeasonalAdvice(string season, string icon, string summary, string actionItem)
        {
            Season = season;
            Icon = icon;
            Summary = summary;
            ActionItem = actionItem;
        }
    }

    // =========================================================================
    // ABSTRACT BASE CLASS: Abstraction & Encapsulation
    // =========================================================================

    public abstract class PlantCareBase
    {
        public string Name { get; set; }
        public string Latin { get; set; }
        public string Category { get; set; }
        public string Slug { get; set; }
        public string Difficulty { get; set; }
        public string Description { get; set; }

        public string WaterFrequency { get; set; }
        public string WaterDetail { get; set; }
        public string SunlightRequirement { get; set; }
        public string SunlightDetail { get; set; }
        public string TemperatureRange { get; set; }
        public string TemperatureDetail { get; set; }
        public string HumidityRequirement { get; set; }
        public string HumidityDetail { get; set; }

        public string SoilMix { get; set; }
        public string FertilizerInfo { get; set; }
        public string PruningInfo { get; set; }
        public string PropagationInfo { get; set; }

        public int DefaultWateringIntervalDays { get; set; }

        public List<string> CustomChecklist { get; set; }
        public List<CareTroubleshooting> CustomTroubleshooting { get; set; }
        public List<SeasonalAdvice> CustomSeasonal { get; set; }

        public string Image
        {
            get { return "../Assets/Images/plants/" + Slug + ".svg"; }
        }

        // Polymorphic methods implemented by specialized plant types
        public abstract List<CareInstruction> GetCareInstructions();
        public abstract List<string> GetProTips();
        public abstract List<string> GetChecklist();
        public abstract List<CareTroubleshooting> GetTroubleshooting();
        public abstract List<SeasonalAdvice> GetSeasonalCalendar();

        public virtual string GetDifficultyBadgeClass()
        {
            if (Difficulty == "Easy" || Difficulty == "Beginner Friendly" || Difficulty == "Very Easy")
                return "tag tag-green";
            return "tag";
        }
    }

    // =========================================================================
    // DERIVED SPECIALIZED CLASSES: Inheritance & Polymorphism
    // =========================================================================

    public class IndoorPlantCare : PlantCareBase
    {
        public IndoorPlantCare(string name, string latin, string slug, string difficulty, string desc,
            string water, string sun, string temp, string humidity, int waterDays)
        {
            Name = name;
            Latin = latin;
            Category = "Indoor";
            Slug = slug;
            Difficulty = difficulty;
            Description = desc;
            WaterFrequency = water;
            SunlightRequirement = sun;
            TemperatureRange = temp;
            HumidityRequirement = humidity;
            DefaultWateringIntervalDays = waterDays;
        }

        public override List<CareInstruction> GetCareInstructions()
        {
            return new List<CareInstruction>
            {
                new CareInstruction("Watering Schedule", "💧", "Hydration", WaterFrequency,
                    "Always test moisture 2 inches down. Water thoroughly until moisture drains out the base. Never allow standing water in outer cachepots."),
                new CareInstruction("Light Exposure", "☀️", "Sunlight", SunlightRequirement,
                    "Flourishes best in medium to bright indirect light. Avoid scorching direct mid-day rays which burn delicate indoor foliage."),
                new CareInstruction("Soil & Potting", "🪴", "Substrate", SoilMix ?? "Well-draining indoor potting mix with peat and perlite",
                    "Use a pot with drainage holes. A peat-moss and perlite blend ensures root aeration and stops fungal rot."),
                new CareInstruction("Feeding & Nutrition", "🧪", "Fertilizer", FertilizerInfo ?? "Diluted 20-20-20 monthly",
                    "Feed with liquid houseplant fertilizer diluted to half strength once a month in active spring and summer months."),
                new CareInstruction("Leaf Grooming", "✂️", "Maintenance", PruningInfo ?? "Monthly wipe down",
                    "Gently wipe leaves with a damp cloth once a month to remove household dust and restore maximal photosynthetic absorption."),
                new CareInstruction("Propagation", "🌱", "Reproduction", PropagationInfo ?? "Division or stem cuttings",
                    "Propagate easily through division of underground rhizomes or stem cuttings rooted directly in fresh water or moist perlite.")
            };
        }

        public override List<string> GetProTips()
        {
            return new List<string>
            {
                "Rotate the pot 90 degrees every week so all sides receive balanced light for upright, uniform growth.",
                "Always use room-temperature water; icy cold tap water can shock tender root systems.",
                "Aerate compacted potting soil every few months using a clean wooden chopstick gently poked into the soil.",
                "Indoor plants purify living room air by absorbing volatile organic toxins and exchanging carbon dioxide for fresh oxygen."
            };
        }

        public override List<string> GetChecklist()
        {
            if (CustomChecklist != null && CustomChecklist.Count > 0) return CustomChecklist;
            return new List<string>
            {
                "Ensure pot has at least one clear drainage hole at the bottom.",
                "Allow topsoil to dry to the recommended depth before re-watering.",
                "Keep away from direct blast of air conditioner vents or winter heaters.",
                "Wipe leaves periodically to prevent dust accumulation."
            };
        }

        public override List<CareTroubleshooting> GetTroubleshooting()
        {
            if (CustomTroubleshooting != null && CustomTroubleshooting.Count > 0) return CustomTroubleshooting;
            return new List<CareTroubleshooting>
            {
                new CareTroubleshooting("Yellowing lower leaves", "Overwatering or soggy soil", "Reduce watering frequency and confirm drain holes are clear.", "Moderate"),
                new CareTroubleshooting("Crispy brown leaf tips", "Low indoor humidity or dry air", "Mist foliage in the morning or place on a pebble humidity tray.", "Low"),
                new CareTroubleshooting("Drooping or limp stems", "Underwatering or severe thirst", "Give a thorough bottom-soak watering until the soil rehydrates.", "Low"),
                new CareTroubleshooting("Pale or stretching growth", "Insufficient ambient light", "Relocate closer to a bright, filtered east-facing window.", "Low")
            };
        }

        public override List<SeasonalAdvice> GetSeasonalCalendar()
        {
            if (CustomSeasonal != null && CustomSeasonal.Count > 0) return CustomSeasonal;
            return new List<SeasonalAdvice>
            {
                new SeasonalAdvice("Spring", "🌱", "Active Growth Kickoff", "Resume monthly half-strength feeding and repot into a 2-inch larger container if root-bound."),
                new SeasonalAdvice("Summer", "☀️", "Peak Hydration & Airflow", "Check soil moisture more often; maintain gentle air movement to avoid heat stagnation."),
                new SeasonalAdvice("Autumn", "🍂", "Growth Slowdown", "Gradually taper off watering intervals and stop fertilizer as daylight hours decrease."),
                new SeasonalAdvice("Winter", "❄️", "Dormant Rest Phase", "Cut watering by nearly half; keep away from drafty window sills and cold night air.")
            };
        }
    }

    public class FloweringPlantCare : PlantCareBase
    {
        public FloweringPlantCare(string name, string latin, string slug, string difficulty, string desc,
            string water, string sun, string temp, string humidity, int waterDays)
        {
            Name = name;
            Latin = latin;
            Category = "Flowering";
            Slug = slug;
            Difficulty = difficulty;
            Description = desc;
            WaterFrequency = water;
            SunlightRequirement = sun;
            TemperatureRange = temp;
            HumidityRequirement = humidity;
            DefaultWateringIntervalDays = waterDays;
        }

        public override List<CareInstruction> GetCareInstructions()
        {
            return new List<CareInstruction>
            {
                new CareInstruction("Watering Routine", "💧", "Hydration", WaterFrequency,
                    "Keep soil evenly moist but never saturated. Always water at the base of the plant to prevent foliar fungal infections."),
                new CareInstruction("Sunlight Needs", "☀️", "Sunlight", SunlightRequirement,
                    "Requires 6 or more hours of direct sunshine daily. Bountiful blooms require substantial photosynthetic energy."),
                new CareInstruction("Soil Composition", "🪴", "Substrate", SoilMix ?? "Rich, loamy soil with compost (pH 6.0-6.5)",
                    "Plant in rich, loose loam amended with aged compost and worm castings for excellent drainage and nutritional depth."),
                new CareInstruction("Bloom Fertilizer", "🧪", "Fertilizer", FertilizerInfo ?? "High potassium bloom feed bi-weekly",
                    "Feed every 2 weeks during budding with a high-potassium bloom booster to trigger vivid, long-lasting floral displays."),
                new CareInstruction("Deadheading & Pruning", "✂️", "Maintenance", PruningInfo ?? "Prune spent blooms regularly",
                    "Snip off faded flowers promptly above a 5-leaflet leaf. Pruning spent blooms prevents seed setting and triggers new buds."),
                new CareInstruction("Propagation", "🌱", "Reproduction", PropagationInfo ?? "Stem cuttings in rooting powder",
                    "Take 4-6 inch semi-hardwood cuttings in early summer, dip in rooting hormone, and plant in moist perlite under cover.")
            };
        }

        public override List<string> GetProTips()
        {
            return new List<string>
            {
                "Always water in the early morning at soil level so splashed leaves dry quickly in the sun, stopping fungal black spot.",
                "Deadhead spent flowers twice a week to channel energy into creating continuous waves of fresh blossoms.",
                "Spread 2 inches of organic mulch around the root perimeter to retain soil coolness and moisture.",
                "Inspect leaf undersides weekly for aphids, thrips, or spider mites, and spray with neem oil if spotted."
            };
        }

        public override List<string> GetChecklist()
        {
            if (CustomChecklist != null && CustomChecklist.Count > 0) return CustomChecklist;
            return new List<string>
            {
                "Ensure at least 6 hours of direct sun daily.",
                "Water soil directly; do not wet flower petals or dense foliage.",
                "Deadhead spent blooms regularly to encourage re-flowering.",
                "Feed bi-weekly with potassium-rich bloom fertilizer."
            };
        }

        public override List<CareTroubleshooting> GetTroubleshooting()
        {
            if (CustomTroubleshooting != null && CustomTroubleshooting.Count > 0) return CustomTroubleshooting;
            return new List<CareTroubleshooting>
            {
                new CareTroubleshooting("Flower buds dropping prematurely", "Dry roots or sudden temperature drop", "Maintain consistent soil hydration and shelter from violent winds.", "Moderate"),
                new CareTroubleshooting("Black circular spots on foliage", "Fungal Black Spot (Diplocarpon)", "Remove diseased leaves, spray copper fungicide, keep leaves dry.", "High"),
                new CareTroubleshooting("White powdery film on leaves", "Powdery Mildew fungus", "Improve spacing for airflow and apply organic neem oil spray.", "Moderate"),
                new CareTroubleshooting("Leaves green but zero flowers", "Excess nitrogen or insufficient sun", "Switch to high-potassium fertilizer and move into direct sunlight.", "Low")
            };
        }

        public override List<SeasonalAdvice> GetSeasonalCalendar()
        {
            if (CustomSeasonal != null && CustomSeasonal.Count > 0) return CustomSeasonal;
            return new List<SeasonalAdvice>
            {
                new SeasonalAdvice("Spring", "🌱", "Pruning & Fresh Feeding", "Perform main shaping prune just above outward-facing buds and apply balanced slow-release fertilizer."),
                new SeasonalAdvice("Summer", "☀️", "Peak Flowering & Hydration", "Water frequently during heat waves and deadhead spent blooms weekly for continuous colour."),
                new SeasonalAdvice("Autumn", "🍂", "Post-Bloom Cleanup", "Clear all fallen leaves from soil bed to remove overwintering fungal spores and pests."),
                new SeasonalAdvice("Winter", "❄️", "Dormancy Protection", "Apply heavy root mulch to insulate root system from freezing ground temperatures.")
            };
        }
    }

    public class SucculentPlantCare : PlantCareBase
    {
        public SucculentPlantCare(string name, string latin, string slug, string difficulty, string desc,
            string water, string sun, string temp, string humidity, int waterDays)
        {
            Name = name;
            Latin = latin;
            Category = "Succulents";
            Slug = slug;
            Difficulty = difficulty;
            Description = desc;
            WaterFrequency = water;
            SunlightRequirement = sun;
            TemperatureRange = temp;
            HumidityRequirement = humidity;
            DefaultWateringIntervalDays = waterDays;
        }

        public override List<CareInstruction> GetCareInstructions()
        {
            return new List<CareInstruction>
            {
                new CareInstruction("Soak & Dry Watering", "💧", "Hydration", WaterFrequency,
                    "Strictly adhere to the 'soak and dry' method: saturate the soil completely, then do not water again until 100% dry."),
                new CareInstruction("Direct Sunlight", "☀️", "Sunlight", SunlightRequirement,
                    "Loves bright, sunny locations with 5-6 hours of daily sunlight. South or west-facing windows are ideal."),
                new CareInstruction("Gritty Cactus Soil", "🪴", "Substrate", SoilMix ?? "50% potting soil, 50% coarse perlite/pumice",
                    "Plant exclusively in porous, fast-draining cactus mix. Standing water or clay soil will rapidly rot roots."),
                new CareInstruction("Minimal Feeding", "🧪", "Fertilizer", FertilizerInfo ?? "Quarter-strength fertilizer 2x per year",
                    "Succulents require very low nutrient concentrations. Feed only once in spring and once in summer with diluted feed."),
                new CareInstruction("Pruning & Offsets", "✂️", "Maintenance", PruningInfo ?? "Remove dried leaves from base",
                    "Gently peel away shriveled, dried lower leaves to maintain air movement around the base crown."),
                new CareInstruction("Propagation", "🌱", "Reproduction", PropagationInfo ?? "Leaf or offset division",
                    "Propagate effortlessly by plucking healthy plump leaves or separating baby plant offsets (pups) at the root line.")
            };
        }

        public override List<string> GetProTips()
        {
            return new List<string>
            {
                "Unglazed terracotta pots are the best containers for succulents because porous clay naturally breathes and wicks out dampness.",
                "The Leaf Squeeze Test: Gently pinch an outer leaf. If plump and firm, do not water. If soft or slightly wrinkly, it is time to soak.",
                "Never mist succulent leaves with spray bottles; moisture trapped in rosettes causes fungal rot.",
                "Protect strictly from freezing frost; succulent water-filled leaf cells will rupture if frozen."
            };
        }

        public override List<string> GetChecklist()
        {
            if (CustomChecklist != null && CustomChecklist.Count > 0) return CustomChecklist;
            return new List<string>
            {
                "Always use pots with functional drainage holes.",
                "Allow soil to dry out 100% between waterings.",
                "Provide at least 5 hours of bright light daily.",
                "Never let the pot sit in collected tray runoff."
            };
        }

        public override List<CareTroubleshooting> GetTroubleshooting()
        {
            if (CustomTroubleshooting != null && CustomTroubleshooting.Count > 0) return CustomTroubleshooting;
            return new List<CareTroubleshooting>
            {
                new CareTroubleshooting("Translucent, mushy, soft leaves", "Overwatering and root rot", "Cease watering immediately, cut away rotten roots, and repot in dry gritty mix.", "High"),
                new CareTroubleshooting("Wrinkled, puckered, thinning leaves", "Underwatering and dehydration", "Give a thorough bottom soak until root ball absorbs water, then let drain.", "Low"),
                new CareTroubleshooting("Stretched, elongated, skinny stems", "Etiolation from lack of sunlight", "Gradually move plant to a much sunnier window location.", "Low"),
                new CareTroubleshooting("Cotton-like white fuzzy specks", "Mealybug infestation", "Dab bugs directly with a cotton swab dipped in 70% isopropyl alcohol.", "Moderate")
            };
        }

        public override List<SeasonalAdvice> GetSeasonalCalendar()
        {
            if (CustomSeasonal != null && CustomSeasonal.Count > 0) return CustomSeasonal;
            return new List<SeasonalAdvice>
            {
                new SeasonalAdvice("Spring", "🌱", "Repotting & Offset Separation", "Repot if pot-bound, divide daughter pups, and give the first deep spring watering."),
                new SeasonalAdvice("Summer", "☀️", "Sun & Ventilation", "Ensure good airflow during hot spells; water only after total pot dryness."),
                new SeasonalAdvice("Autumn", "🍂", "Reducing Moisture", "Lengthen days between waterings as outdoor temps drop and daylight decreases."),
                new SeasonalAdvice("Winter", "❄️", "Near-Dry Dormancy", "Water sparingly once every 3-4 weeks; keep warm and away from freezing window glass.")
            };
        }
    }

    public class HerbPlantCare : PlantCareBase
    {
        public HerbPlantCare(string name, string latin, string slug, string difficulty, string desc,
            string water, string sun, string temp, string humidity, int waterDays)
        {
            Name = name;
            Latin = latin;
            Category = "Herbs";
            Slug = slug;
            Difficulty = difficulty;
            Description = desc;
            WaterFrequency = water;
            SunlightRequirement = sun;
            TemperatureRange = temp;
            HumidityRequirement = humidity;
            DefaultWateringIntervalDays = waterDays;
        }

        public override List<CareInstruction> GetCareInstructions()
        {
            return new List<CareInstruction>
            {
                new CareInstruction("Hydration Routine", "💧", "Hydration", WaterFrequency,
                    "Keep soil evenly moist. Herbs possess shallow, delicate roots that dry out quickly in sunny weather."),
                new CareInstruction("Sunlight Exposure", "☀️", "Sunlight", SunlightRequirement,
                    "Flourishes under 5-8 hours of direct sunshine. High solar energy is required to concentrate aromatic essential oils."),
                new CareInstruction("Soil Requirements", "🪴", "Substrate", SoilMix ?? "Nutrient-rich, well-draining garden potting soil",
                    "Use loose, crumbly soil rich in organic vermicompost with moderate drainage capacity."),
                new CareInstruction("Organic Feeding", "🧪", "Fertilizer", FertilizerInfo ?? "Mild organic seaweed liquid monthly",
                    "Apply mild organic fish emulsion or seaweed fertilizer once a month. Avoid chemical nitrogen which dilutes aroma."),
                new CareInstruction("Pinching & Harvesting", "✂️", "Maintenance", PruningInfo ?? "Pinch tips weekly for bushiness",
                    "Regularly pinch the top growing tips and snip off flower spikes to force side branching and abundant fresh culinary leaves."),
                new CareInstruction("Propagation", "🌱", "Reproduction", PropagationInfo ?? "Stem cuttings in water",
                    "Snip 4-inch fresh tender stems, strip lower leaves, and place in water on a windowsill. Roots develop in 5-10 days.")
            };
        }

        public override List<string> GetProTips()
        {
            return new List<string>
            {
                "Always harvest herbs in the morning after dew dries but before mid-day sun heats up the essential oils.",
                "Pinch out flower spikes immediately: once herbs flower, the leaves become bitter and woody.",
                "Prune the top third of the plant regularly: the more you harvest herbs, the more vigorously they grow back!",
                "For potted herbs on windowsills, rotate the pot 180 degrees every few days to keep growth straight."
            };
        }

        public override List<string> GetChecklist()
        {
            if (CustomChecklist != null && CustomChecklist.Count > 0) return CustomChecklist;
            return new List<string>
            {
                "Harvest regularly by cutting above leaf nodes.",
                "Pinch off all emerging flower buds promptly.",
                "Keep soil consistently moist without waterlogging.",
                "Provide at least 5 hours of bright sunshine daily."
            };
        }

        public override List<CareTroubleshooting> GetTroubleshooting()
        {
            if (CustomTroubleshooting != null && CustomTroubleshooting.Count > 0) return CustomTroubleshooting;
            return new List<CareTroubleshooting>
            {
                new CareTroubleshooting("Sudden full-plant wilting/drooping", "Dry root zone", "Water deeply at the base immediately; plants perk back up within 30 minutes.", "Low"),
                new CareTroubleshooting("Yellowing lower foliage", "Nitrogen depletion or overwatering", "Feed with balanced organic compost tea and allow top inch to dry.", "Low"),
                new CareTroubleshooting("Bitter or pungent tasting leaves", "Plant is bolting or flowering", "Pinch off all flower buds and harvest younger top leaves.", "Low"),
                new CareTroubleshooting("Fine webbing and tiny speckled spots", "Spider mites in dry conditions", "Rinse foliage thoroughly with cool water spray and mist leaves.", "Moderate")
            };
        }

        public override List<SeasonalAdvice> GetSeasonalCalendar()
        {
            if (CustomSeasonal != null && CustomSeasonal.Count > 0) return CustomSeasonal;
            return new List<SeasonalAdvice>
            {
                new SeasonalAdvice("Spring", "🌱", "Sowing & Fresh Growth", "Start fresh seeds or root cuttings; pinch top tips to encourage dense multiple branches."),
                new SeasonalAdvice("Summer", "☀️", "Peak Harvesting", "Harvest leaves regularly; water daily during hot spells and maintain morning sunlight."),
                new SeasonalAdvice("Autumn", "🍂", "Preserving & Bringing Indoors", "Harvest surplus herbs to dry or freeze; move sensitive potted herbs indoors before frost."),
                new SeasonalAdvice("Winter", "❄️", "Indoor Windowsill Care", "Place in the brightest south-facing windowsill; reduce watering and avoid cold drafts.")
            };
        }
    }

    // =========================================================================
    // PLANT CARE REPOSITORY / SERVICE: Factory & Collections
    // =========================================================================

    public static class PlantCareRepository
    {
        private static readonly Dictionary<string, PlantCareBase> _plants =
            new Dictionary<string, PlantCareBase>(StringComparer.OrdinalIgnoreCase);

        static PlantCareRepository()
        {
            // 1. Snake Plant (Indoor)
            Register(new IndoorPlantCare(
                "Snake Plant", "Sansevieria trifasciata", "snake-plant", "Beginner Friendly",
                "Snake Plant is a nearly indestructible architectural indoor plant that filters air toxins and thrives on minimal care.",
                "Every 10-14 days", "Low to bright indirect", "15-29 C", "30-50%", 12));

            // 2. Rose (Flowering)
            Register(new FloweringPlantCare(
                "Rose", "Rosa rubiginosa", "rose", "Moderate",
                "The classic queen of flowers, renowned for fragrant blooms, requiring steady sunshine, rich soil, and attentive hydration.",
                "Every 2-3 days", "Full sun (6+ hours)", "18-24 C", "50-60%", 3));

            // 3. Aloe Vera (Succulents)
            Register(new SucculentPlantCare(
                "Aloe Vera", "Aloe barbadensis", "aloe-vera", "Very Easy",
                "A renowned succulent featuring thick, fleshy leaves filled with cooling medicinal gel. Exceptionally drought-hardy.",
                "Every 2-3 weeks", "Bright indirect to full sun", "13-27 C", "30-40%", 16));

            // 4. Tulsi (Herbs)
            Register(new HerbPlantCare(
                "Tulsi", "Ocimum tenuiflorum", "tulsi", "Easy",
                "Holy Basil is a revered medicinal herb in Ayurvedic traditions, known for fragrant aromatic leaves and immune-supporting teas.",
                "Every 1-2 days", "Full sun (4-6 hours)", "20-35 C", "50-70%", 2));

            // 5. Money Plant (Indoor)
            Register(new IndoorPlantCare(
                "Money Plant", "Epipremnum aureum", "money-plant", "Beginner Friendly",
                "Also known as Golden Pothos, this lush trailing vine features heart-shaped marbled leaves and thrives in soil or water.",
                "Every 7-10 days", "Medium to bright indirect", "18-30 C", "40-60%", 8));

            // 6. Mint (Herbs)
            Register(new HerbPlantCare(
                "Mint", "Mentha spicata", "mint", "Very Easy",
                "A fast-growing culinary powerhouse with refreshing aromatic leaves. Best grown in dedicated pots to contain vigorous runners.",
                "Every 1-2 days", "Full sun to partial shade", "15-25 C", "50-70%", 2));

            // 7. Basil (Herbs)
            Register(new HerbPlantCare(
                "Basil", "Ocimum basilicum", "basil", "Easy",
                "Sweet basil produces aromatic, tender green leaves indispensable in pesto, pasta, and fresh summer salads.",
                "Every 2-3 days", "Full sunlight (6-8 hours)", "20-32 C", "40-60%", 3));

            // 8. Hibiscus (Flowering)
            Register(new FloweringPlantCare(
                "Hibiscus", "Hibiscus rosa-sinensis", "hibiscus", "Moderate",
                "Tropical showstopper producing enormous, trumpet-shaped blossoms in vivid scarlet, pink, and yellow hues.",
                "Daily in summer / every 2-3 days", "Full direct sunlight", "18-32 C", "60-75%", 2));

            // 9. Marigold (Flowering)
            Register(new FloweringPlantCare(
                "Marigold", "Tagetes erecta", "marigold", "Very Easy",
                "Vibrant gold and orange blossoms that naturally repel garden pests while blooming profusely from spring through autumn.",
                "Every 2-3 days", "Full sun (6+ hours)", "18-35 C", "40-60%", 3));

            // 10. Lavender (Herbs)
            Register(new HerbPlantCare(
                "Lavender", "Lavandula angustifolia", "lavender", "Moderate",
                "Beloved Mediterranean herb famed for soothing purple flower spikes, fragrant essential oils, and drought resilience.",
                "Every 10-14 days", "Full direct sunshine", "15-30 C", "30-45%", 11));

            // 11. Jade Plant (Succulents)
            Register(new SucculentPlantCare(
                "Jade Plant", "Crassula ovata", "jade-plant", "Beginner Friendly",
                "A symbol of good luck and prosperity, this resilient succulent forms a thick tree-like trunk and jade-green fleshy leaves.",
                "Every 2-3 weeks", "Bright sun with partial shade", "18-24 C", "30-50%", 16));

            // 12. Peace Lily (Indoor)
            Register(new IndoorPlantCare(
                "Peace Lily", "Spathiphyllum wallisii", "peace-lily", "Easy",
                "An elegant indoor favorite with glossy dark green leaves and pristine white spathes that cleans indoor air efficiently.",
                "Every 5-7 days", "Low to medium indirect light", "18-27 C", "50-70%", 6));
        }

        private static void Register(PlantCareBase plant)
        {
            _plants[plant.Name] = plant;
            _plants[plant.Slug] = plant;
        }

        public static PlantCareBase GetPlantCare(string nameOrSlug)
        {
            if (string.IsNullOrWhiteSpace(nameOrSlug))
                nameOrSlug = "Snake Plant";

            try
            {
                // Fetch dynamic plant data from MySQL database
                DataRow row = DbHelper.GetPlantDetails(nameOrSlug);
                if (row != null)
                {
                    long plantId = Convert.ToInt64(row["plant_id"]);
                    string name = row["common_name"] != DBNull.Value ? row["common_name"].ToString() : "Rose";
                    string latin = row["scientific_name"] != DBNull.Value ? row["scientific_name"].ToString() : "";
                    string category = row["category_name"] != DBNull.Value ? row["category_name"].ToString() : "Indoor";
                    string slug = name.Trim().ToLower().Replace(" ", "-");
                    string diff = row["difficulty_level"] != DBNull.Value ? row["difficulty_level"].ToString() : "Easy";
                    string desc = row["description"] != DBNull.Value ? row["description"].ToString() : "";
                    string water = row["watering_frequency"] != DBNull.Value ? row["watering_frequency"].ToString() : "Every 2-3 days";
                    string sun = row["sunlight_requirement"] != DBNull.Value ? row["sunlight_requirement"].ToString() : "Bright indirect light";

                    string temp = (row["temperature_min_c"] != DBNull.Value && row["temperature_max_c"] != DBNull.Value)
                        ? string.Format("{0:0}-{1:0} C", row["temperature_min_c"], row["temperature_max_c"])
                        : "18-28 C";
                    string humidity = (row["humidity_min_percent"] != DBNull.Value && row["humidity_max_percent"] != DBNull.Value)
                        ? string.Format("{0:0}-{1:0}%", row["humidity_min_percent"], row["humidity_max_percent"])
                        : "40-60%";

                    int waterDays = 3;
                    if (water.IndexOf("daily", StringComparison.OrdinalIgnoreCase) >= 0) waterDays = 1;
                    else if (water.IndexOf("week", StringComparison.OrdinalIgnoreCase) >= 0) waterDays = 7;
                    else if (water.IndexOf("2-3 week", StringComparison.OrdinalIgnoreCase) >= 0) waterDays = 14;

                    // Polymorphic OOP instantiation based on database category
                    PlantCareBase plantObj = null;
                    if (category.Equals("Indoor", StringComparison.OrdinalIgnoreCase))
                    {
                        plantObj = new IndoorPlantCare(name, latin, slug, diff, desc, water, sun, temp, humidity, waterDays);
                    }
                    else if (category.Equals("Flowering", StringComparison.OrdinalIgnoreCase))
                    {
                        plantObj = new FloweringPlantCare(name, latin, slug, diff, desc, water, sun, temp, humidity, waterDays);
                    }
                    else if (category.Equals("Succulents", StringComparison.OrdinalIgnoreCase))
                    {
                        plantObj = new SucculentPlantCare(name, latin, slug, diff, desc, water, sun, temp, humidity, waterDays);
                    }
                    else
                    {
                        plantObj = new HerbPlantCare(name, latin, slug, diff, desc, water, sun, temp, humidity, waterDays);
                    }

                    plantObj.SoilMix = row["soil_composition"] != DBNull.Value ? row["soil_composition"].ToString() : null;
                    plantObj.FertilizerInfo = row["fertilizer_guidance"] != DBNull.Value ? row["fertilizer_guidance"].ToString() : null;
                    plantObj.PruningInfo = row["pruning_guidance"] != DBNull.Value ? row["pruning_guidance"].ToString() : null;
                    plantObj.PropagationInfo = row["propagation_guidance"] != DBNull.Value ? row["propagation_guidance"].ToString() : null;

                    // Fetch dynamic checklist items from MySQL
                    DataTable dtChecklist = DbHelper.GetPlantChecklist(plantId);
                    if (dtChecklist != null && dtChecklist.Rows.Count > 0)
                    {
                        plantObj.CustomChecklist = new List<string>();
                        foreach (DataRow cr in dtChecklist.Rows)
                        {
                            plantObj.CustomChecklist.Add(cr["item_text"].ToString());
                        }
                    }

                    // Fetch dynamic conditions from MySQL
                    DataTable dtConditions = DbHelper.GetPlantConditions(plantId);
                    if (dtConditions != null && dtConditions.Rows.Count > 0)
                    {
                        plantObj.CustomTroubleshooting = new List<CareTroubleshooting>();
                        foreach (DataRow condRow in dtConditions.Rows)
                        {
                            plantObj.CustomTroubleshooting.Add(new CareTroubleshooting(
                                condRow["condition_name"].ToString(),
                                condRow["symptoms"] != DBNull.Value ? condRow["symptoms"].ToString() : "Foliar discoloration",
                                condRow["recommended_treatment"] != DBNull.Value ? condRow["recommended_treatment"].ToString() : "Treat promptly",
                                condRow["severity"] != DBNull.Value ? condRow["severity"].ToString() : "Moderate"
                            ));
                        }
                    }

                    // Fetch dynamic seasonal care from MySQL
                    DataTable dtSeasonal = DbHelper.GetPlantSeasonalCare(plantId);
                    if (dtSeasonal != null && dtSeasonal.Rows.Count > 0)
                    {
                        plantObj.CustomSeasonal = new List<SeasonalAdvice>();
                        foreach (DataRow sRow in dtSeasonal.Rows)
                        {
                            string season = sRow["season"].ToString();
                            string sIcon = season == "Spring" ? "🌱" : (season == "Summer" ? "☀️" : (season == "Autumn" ? "🍂" : "❄️"));
                            plantObj.CustomSeasonal.Add(new SeasonalAdvice(
                                season,
                                sIcon,
                                sRow["title"] != DBNull.Value ? sRow["title"].ToString() : season + " Routine",
                                sRow["care_instructions"].ToString()
                            ));
                        }
                    }

                    return plantObj;
                }
            }
            catch { }

            // Fallback to in-memory registration
            PlantCareBase found;
            if (_plants.TryGetValue(nameOrSlug.Trim(), out found))
                return found;

            string normalized = nameOrSlug.Trim().ToLower().Replace(" ", "-");
            if (_plants.TryGetValue(normalized, out found))
                return found;

            return _plants["Snake Plant"]; // graceful default
        }

        public static List<PlantCareBase> GetAllPlants()
        {
            // Return unique plants
            List<PlantCareBase> list = new List<PlantCareBase>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in _plants.Values)
            {
                if (!seen.Contains(p.Name))
                {
                    seen.Add(p.Name);
                    list.Add(p);
                }
            }
            return list;
        }

        // Delegate for filtering rules
        public delegate bool CareFilterRule(PlantCareBase plant);

        public static List<PlantCareBase> Filter(List<PlantCareBase> list, CareFilterRule rule)
        {
            List<PlantCareBase> result = new List<PlantCareBase>();
            foreach (var p in list)
            {
                if (rule(p)) result.Add(p);
            }
            return result;
        }
    }

    // =========================================================================
    // CODE-BEHIND PAGE CLASS: Event Handling & State Management
    // =========================================================================

    public partial class CareGuide : System.Web.UI.Page
    {
        protected PlantCareBase CurrentPlant;
        protected string SelectedCategory = "All";
        protected string LastWateredDisplay = "Not logged yet";
        protected string NextWateringDisplay = "Recommended today";

        protected void Page_Load(object sender, EventArgs e)
        {
            string plantQuery = Request.QueryString["plant"] ?? Request.QueryString["slug"];
            SelectedCategory = Request.QueryString["cat"] ?? "All";

            if (!IsPostBack)
            {
                PopulatePlantDropdown();

                if (!string.IsNullOrEmpty(plantQuery))
                {
                    CurrentPlant = PlantCareRepository.GetPlantCare(plantQuery);
                    if (ddlPlants.Items.FindByValue(CurrentPlant.Name) != null)
                    {
                        ddlPlants.SelectedValue = CurrentPlant.Name;
                    }
                }
                else
                {
                    CurrentPlant = PlantCareRepository.GetPlantCare(ddlPlants.SelectedValue);
                }
            }
            else
            {
                CurrentPlant = PlantCareRepository.GetPlantCare(ddlPlants.SelectedValue);
            }

            // Save last viewed plant in Session (State Management)
            Session["LastViewedPlant"] = CurrentPlant.Name;

            LoadWateringState();
            BindCareData();
        }

        private void PopulatePlantDropdown()
        {
            ddlPlants.Items.Clear();
            try
            {
                DataTable dt = DbHelper.GetPlants(SelectedCategory == "All" ? null : SelectedCategory);
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        string name = r["common_name"].ToString();
                        string cat = r["category_name"].ToString();
                        ddlPlants.Items.Add(new ListItem(name + " (" + cat + ")", name));
                    }
                    return;
                }
            }
            catch { }

            // Fallback
            List<PlantCareBase> all = PlantCareRepository.GetAllPlants();
            if (SelectedCategory != "All")
            {
                all = PlantCareRepository.Filter(all, p => p.Category.Equals(SelectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var plant in all)
            {
                ddlPlants.Items.Add(new ListItem(plant.Name + " (" + plant.Category + ")", plant.Name));
            }
        }

        private void LoadWateringState()
        {
            string sessionKey = "WateringDate_" + CurrentPlant.Slug;
            if (Session[sessionKey] is DateTime lastDate)
            {
                LastWateredDisplay = lastDate.ToString("dd MMM yyyy, h:mm tt");
                DateTime nextDue = lastDate.AddDays(CurrentPlant.DefaultWateringIntervalDays);
                NextWateringDisplay = nextDue.ToString("dd MMM yyyy") + " (" + CurrentPlant.WaterFrequency + ")";
            }
            else
            {
                LastWateredDisplay = "No check-in logged yet";
                NextWateringDisplay = "Due every " + CurrentPlant.WaterFrequency.ToLower();
            }
        }

        private void BindCareData()
        {
            // Bind Repeaters with polymorphic data from current plant object
            rptCareGrid.DataSource = CurrentPlant.GetCareInstructions();
            rptCareGrid.DataBind();

            rptProTips.DataSource = CurrentPlant.GetProTips();
            rptProTips.DataBind();

            rptChecklist.DataSource = CurrentPlant.GetChecklist();
            rptChecklist.DataBind();

            rptTroubleshooting.DataSource = CurrentPlant.GetTroubleshooting();
            rptTroubleshooting.DataBind();

            rptSeasonalCare.DataSource = CurrentPlant.GetSeasonalCalendar();
            rptSeasonalCare.DataBind();
        }

        protected void ddlPlants_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Redirect with query string to maintain clear bookmarkable URLs
            Response.Redirect("CareGuide.aspx?plant=" + Server.UrlEncode(ddlPlants.SelectedValue));
        }

        protected void btnLogWatering_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string sessionKey = "WateringDate_" + CurrentPlant.Slug;
            Session[sessionKey] = now;

            DateTime nextDue = now.AddDays(CurrentPlant.DefaultWateringIntervalDays);
            LastWateredDisplay = now.ToString("dd MMM yyyy, h:mm tt");
            NextWateringDisplay = nextDue.ToString("dd MMM yyyy");

            lblStatusAlert.Visible = true;
            lblStatusAlert.CssClass = "alert alert-success";
            lblStatusAlert.Text = string.Format(
                "<strong>Watering recorded!</strong> You successfully logged watering for <strong>{0}</strong> on {1}. Next watering recommended on <strong>{2}</strong>.",
                CurrentPlant.Name, now.ToString("dd MMM, h:mm tt"), nextDue.ToString("dddd, dd MMMM yyyy"));
        }

        protected void btnSetReminder_Click(object sender, EventArgs e)
        {
            Session["Reminder_" + CurrentPlant.Slug] = true;

            lblStatusAlert.Visible = true;
            lblStatusAlert.CssClass = "alert alert-info";
            lblStatusAlert.Text = string.Format(
                "<strong>Care reminder activated!</strong> We will remind you on your dashboard when {0} needs its next drink ({1}).",
                CurrentPlant.Name, CurrentPlant.WaterFrequency);
        }

        protected string TabClass(string category)
        {
            return SelectedCategory.Equals(category, StringComparison.OrdinalIgnoreCase) ? "tab active" : "tab";
        }
    }
}
