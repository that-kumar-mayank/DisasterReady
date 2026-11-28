
namespace DisasterReady.Data
{
    // Model representing an emergency helpline.
    public record EmergencyContactInfo(
        string Name,
        string Number,
        string Category,
        string Icon,
        string Description
    );

    // Model representing an official online resource.
    public record DisasterResource(
        string Name,
        string Organisation,
        string Icon,
        string Description,
        string Url
    );

    public static class EmergencyData
    {
        // Retrieve all emergency contacts.
        public static List<EmergencyContactInfo> GetContacts()
        {
            return new List<EmergencyContactInfo>
            {
                new(
                    "National Emergency Assistance",
                    "112",
                    "General Emergency",
                    "🚨",
                    "Integrated emergency assistance for police, fire, medical and other emergencies."
                ),

                new(
                    "Police",
                    "100",
                    "Public Safety",
                    "🚔",
                    "Police assistance and public safety emergencies."
                ),

                new(
                    "Fire and Rescue",
                    "101",
                    "Public Safety",
                    "🚒",
                    "Fire incidents and emergency rescue assistance."
                ),

                new(
                    "Emergency Ambulance",
                    "108",
                    "Medical",
                    "🚑",
                    "Emergency ambulance assistance where this service is available."
                ),

                new(
                    "National Ambulance Service",
                    "102",
                    "Medical",
                    "🏥",
                    "Patient transport services, particularly maternal and child healthcare."
                ),

                new(
                    "District Disaster Assistance",
                    "1077",
                    "Disaster Management",
                    "🛡️",
                    "District-level disaster coordination where the helpline is operational."
                ),

                new(
                    "Child Helpline",
                    "1098",
                    "Community Support",
                    "🧒",
                    "Assistance for children in distress or at risk."
                ),

                new(
                    "Women Helpline",
                    "181",
                    "Community Support",
                    "🤝",
                    "Support for women facing distress or violence, subject to regional availability."
                ),

                new(
                    "Railway Assistance",
                    "139",
                    "Transport",
                    "🚆",
                    "Railway passenger assistance, security and medical support."
                ),

                new(
                    "LPG Leakage Helpline",
                    "1906",
                    "Public Safety",
                    "⚠️",
                    "Assistance for domestic LPG leakage emergencies."
                )
            };
        }

        // Retrieve unique contact categories.
        public static List<string> GetCategories()
        {
            return GetContacts()
                .Select(contact => contact.Category)
                .Distinct()
                .OrderBy(category => category)
                .ToList();
        }

        // Retrieve official disaster management resources.
        public static List<DisasterResource> GetResources()
        {
            return new List<DisasterResource>
            {
                new(
                    "National Disaster Alert Portal",
                    "NDMA - SACHET",
                    "🔔",
                    "Access official disaster alerts and early warnings for locations across India.",
                    "https://sachet.ndma.gov.in/"
                ),

                new(
                    "Weather Forecasts and Warnings",
                    "India Meteorological Department",
                    "🌦️",
                    "Access official weather forecasts, district warnings and severe weather information.",
                    "https://mausam.imd.gov.in/"
                ),

                new(
                    "Flood Forecasting System",
                    "Central Water Commission",
                    "🌊",
                    "Access official flood forecasts and river-related information.",
                    "https://ffs.india-water.gov.in/"
                ),

                new(
                    "Tsunami Early Warning System",
                    "INCOIS",
                    "🌐",
                    "Access official tsunami bulletins and coastal warning information.",
                    "https://tsunami.incois.gov.in/"
                ),

                new(
                    "Emergency Response Support System",
                    "Ministry of Home Affairs",
                    "🚨",
                    "Learn about India's integrated 112 emergency response system.",
                    "https://www.mha.gov.in/emergency-response-support-system-erss"
                ),

                new(
                    "National Helpline Directory",
                    "National Portal of India",
                    "📞",
                    "Find government helplines and additional emergency contact information.",
                    "https://www.india.gov.in/directory/helpline"
                )
            };
        }
    }
}
