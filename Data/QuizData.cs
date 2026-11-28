
namespace DisasterReady.Data
{
    // Model representing a single quiz question.
    public record QuizQuestion(
        string Category,
        string Question,
        string[] Options,
        int CorrectIndex,
        string Explanation
    );

    // Repository containing all quiz questions.
    public static class QuizData
    {
        public static List<QuizQuestion> GetAll()
        {
            return new List<QuizQuestion>
            {
                // ==============================
                // EARTHQUAKE
                // ==============================

                new(
                    "Earthquake",
                    "What should you do during an earthquake while indoors?",
                    [
                        "Use the elevator",
                        "Drop, Cover and Hold On",
                        "Stand near a glass window",
                        "Run downstairs during shaking"
                    ],
                    1,
                    "Protect your head and neck and take cover under sturdy furniture if available."
                ),

                new(
                    "Earthquake",
                    "Where should you move if you are outdoors during an earthquake?",
                    [
                        "Next to a building",
                        "Under an electrical pole",
                        "To an open area away from buildings",
                        "Under a damaged bridge"
                    ],
                    2,
                    "Open areas away from buildings and power lines reduce the risk of falling debris."
                ),

                new(
                    "Earthquake",
                    "What are smaller earthquakes following the main earthquake called?",
                    [
                        "Aftershocks",
                        "Cyclones",
                        "Storm surges",
                        "Heatwaves"
                    ],
                    0,
                    "Aftershocks can occur after the main earthquake and may further damage weakened structures."
                ),

                // ==============================
                // FLOOD
                // ==============================

                new(
                    "Flood",
                    "What should you do if a road is covered by floodwater?",
                    [
                        "Drive through slowly",
                        "Walk through the water",
                        "Follow another vehicle",
                        "Turn back and find a safe route"
                    ],
                    3,
                    "Floodwater can conceal road damage and dangerous currents. Avoid crossing it."
                ),

                new(
                    "Flood",
                    "What should you do when authorities issue an evacuation order?",
                    [
                        "Wait until the water enters your home",
                        "Follow the evacuation instructions",
                        "Ignore the warning",
                        "Go outside to record the flooding"
                    ],
                    1,
                    "Follow official evacuation orders promptly to reduce your exposure to danger."
                ),

                new(
                    "Flood",
                    "Why should you avoid contact with floodwater?",
                    [
                        "It may contain sewage and harmful chemicals",
                        "It always contains ice",
                        "It cannot carry electricity",
                        "It is always safe to drink"
                    ],
                    0,
                    "Floodwater may contain contamination, hidden debris and electrical hazards."
                ),

                // ==============================
                // CYCLONE
                // ==============================

                new(
                    "Cyclone",
                    "What should you do when the eye of a cyclone passes over your area?",
                    [
                        "Go outside immediately",
                        "Open every window",
                        "Remain sheltered until the official all-clear",
                        "Begin outdoor repairs"
                    ],
                    2,
                    "The calm period inside the cyclone's eye is temporary. Dangerous winds can return."
                ),

                new(
                    "Cyclone",
                    "Which indoor location is generally safer during strong cyclone winds?",
                    [
                        "An exposed balcony",
                        "Next to a large glass window",
                        "On the rooftop",
                        "An interior room away from windows"
                    ],
                    3,
                    "When instructed to shelter indoors, stay away from glass and potential flying debris."
                ),

                new(
                    "Cyclone",
                    "Which information source should you prioritise before a cyclone?",
                    [
                        "Official weather and emergency alerts",
                        "Unverified social media posts",
                        "Random forwarded messages",
                        "Personal guesses"
                    ],
                    0,
                    "Official weather forecasts and emergency instructions help you make informed decisions."
                ),

                // ==============================
                // FIRE
                // ==============================

                new(
                    "Fire",
                    "What is the main purpose of a smoke alarm?",
                    [
                        "To extinguish a fire",
                        "To cool a building",
                        "To provide early warning of smoke",
                        "To automatically open every door"
                    ],
                    2,
                    "Working smoke alarms provide early warning and give occupants time to escape."
                ),

                new(
                    "Fire",
                    "What should you do after safely escaping a burning building?",
                    [
                        "Return to collect belongings",
                        "Stay outside and contact emergency services",
                        "Go back to investigate the fire",
                        "Wait inside the entrance"
                    ],
                    1,
                    "Remain outside and let emergency responders manage the fire."
                ),

                new(
                    "Fire",
                    "What should a household fire escape plan include?",
                    [
                        "Only the main entrance",
                        "A place to hide indoors",
                        "A plan to collect valuables first",
                        "Escape routes and an outdoor meeting point"
                    ],
                    3,
                    "Practising escape routes and choosing an outdoor meeting point helps household members reunite safely."
                ),

                // ==============================
                // LANDSLIDE
                // ==============================

                new(
                    "Landslide",
                    "Which of the following can be a landslide warning sign?",
                    [
                        "New cracks in the ground",
                        "Normal sunrise",
                        "Clear drinking water",
                        "A routine power bill"
                    ],
                    0,
                    "New ground cracks or deformation may indicate slope instability."
                ),

                new(
                    "Landslide",
                    "Which weather condition can increase landslide risk?",
                    [
                        "A clear night",
                        "Mild sunshine",
                        "Prolonged heavy rainfall",
                        "Normal indoor temperatures"
                    ],
                    2,
                    "Heavy rainfall can contribute to slope instability and trigger landslides."
                ),

                new(
                    "Landslide",
                    "What should you do after a landslide has occurred?",
                    [
                        "Inspect the unstable slope personally",
                        "Stay away from the affected area",
                        "Climb over the debris",
                        "Immediately enter damaged buildings"
                    ],
                    1,
                    "Further movement may occur. Keep away and follow official safety instructions."
                ),

                // ==============================
                // HEATWAVE
                // ==============================

                new(
                    "Heatwave",
                    "What is a sensible precaution during extreme heat?",
                    [
                        "Exercise outdoors at midday",
                        "Wear heavy winter clothing",
                        "Avoid drinking water",
                        "Stay cool and drink water regularly"
                    ],
                    3,
                    "Cooling and adequate hydration help reduce the risk of heat-related illness."
                ),

                new(
                    "Heatwave",
                    "Which condition requires urgent emergency care?",
                    [
                        "Suspected heatstroke",
                        "Feeling comfortable indoors",
                        "Normal thirst after walking",
                        "Mild hunger"
                    ],
                    0,
                    "Heatstroke is a medical emergency. Call emergency services and begin cooling immediately."
                ),

                new(
                    "Heatwave",
                    "Is it safe to leave a child alone in a parked vehicle during extreme heat?",
                    [
                        "Yes, for an hour",
                        "Yes, if the windows are slightly open",
                        "No, never leave a child alone in a parked vehicle",
                        "Yes, if the vehicle is in the shade"
                    ],
                    2,
                    "Vehicle interiors can become dangerously hot even when windows are partly open."
                ),

                // ==============================
                // LIGHTNING
                // ==============================

                new(
                    "Lightning",
                    "Where should you seek shelter during a thunderstorm?",
                    [
                        "Under an isolated tree",
                        "Inside a substantial building",
                        "In an open field",
                        "Under an outdoor canopy"
                    ],
                    1,
                    "A substantial building or enclosed hard-top vehicle provides safer shelter."
                ),

                new(
                    "Lightning",
                    "How long should you wait after the last thunder before resuming outdoor activities?",
                    [
                        "1 minute",
                        "5 minutes",
                        "10 minutes",
                        "At least 30 minutes"
                    ],
                    3,
                    "Lightning can remain a threat after a storm appears to have passed."
                ),

                new(
                    "Lightning",
                    "Which indoor activity should be avoided during a thunderstorm?",
                    [
                        "Reading a book",
                        "Sitting away from windows",
                        "Taking a shower",
                        "Resting in an interior room"
                    ],
                    2,
                    "Lightning can travel through plumbing, so avoid bathing and showering during thunderstorms."
                ),

                // ==============================
                // TSUNAMI
                // ==============================

                new(
                    "Tsunami",
                    "What should you do after strong or prolonged earthquake shaking near the coast?",
                    [
                        "Move to higher ground inland once shaking stops",
                        "Go to the beach",
                        "Wait beside the ocean",
                        "Ignore the shaking"
                    ],
                    0,
                    "Strong coastal earthquake shaking may be a natural tsunami warning. Evacuate promptly once shaking stops."
                ),

                new(
                    "Tsunami",
                    "Does the arrival of the first tsunami wave mean the danger has ended?",
                    [
                        "Yes, always",
                        "No, additional waves may follow",
                        "Yes, during daylight",
                        "Yes, if the weather is clear"
                    ],
                    1,
                    "A tsunami can produce multiple waves. Remain outside the danger zone until authorities give clearance."
                ),

                new(
                    "Tsunami",
                    "When should you return to a tsunami evacuation zone?",
                    [
                        "Immediately after the first wave",
                        "When the beach becomes quiet",
                        "When other people start returning",
                        "After authorities confirm that it is safe"
                    ],
                    3,
                    "Official clearance is essential because hazardous waves and currents may continue."
                )
            };
        }

        // Retrieve all unique disaster categories.
        public static List<string> GetCategories()
        {
            return GetAll()
                .Select(question => question.Category)
                .Distinct()
                .ToList();
        }

        // Retrieve questions belonging to a selected category.
        public static List<QuizQuestion> GetByCategory(string category)
        {
            if (category == "All Disasters")
            {
                return GetAll();
            }

            return GetAll()
                .Where(question => question.Category == category)
                .ToList();
        }
    }
}
