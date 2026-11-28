
using DisasterReady.Models;

namespace DisasterReady.Data
{
    public static class DisasterData
    {
        public static List<Disaster> GetAll()
        {
            return new List<Disaster>
            {
                // 1. EARTHQUAKE

                new Disaster
                {
                    Id = "earthquake",
                    Name = "Earthquake",
                    Icon = "🌍",

                    Description =
                        "An earthquake is the sudden shaking of the ground caused by movement within the Earth's crust.",

                    Risks =
                    [
                        "Building damage",
                        "Falling objects",
                        "Ground instability",
                        "Damage to essential services"
                    ],

                    Before =
                    [
                        "Secure heavy furniture to walls.",
                        "Prepare an emergency supply kit.",
                        "Identify safe places under sturdy furniture.",
                        "Practice earthquake safety drills."
                    ],

                    During =
                    [
                        "Drop, Cover and Hold On.",
                        "Protect your head and neck.",
                        "Stay away from windows.",
                        "If outdoors, move away from buildings and power lines."
                    ],

                    After =
                    [
                        "Be prepared for aftershocks.",
                        "Check yourself and others for injuries.",
                        "Stay away from damaged structures.",
                        "Follow official emergency instructions."
                    ],

                    Avoid =
                    [
                        "Do not use elevators.",
                        "Do not run outside during indoor shaking.",
                        "Do not enter damaged buildings."
                    ]
                },

                // 2. FLOOD

                new Disaster
                {
                    Id = "flood",
                    Name = "Flood",
                    Icon = "🌊",

                    Description =
                        "A flood occurs when water covers land that is normally dry, often because of heavy rainfall or overflowing rivers.",

                    Risks =
                    [
                        "Drowning",
                        "Water contamination",
                        "Electrical hazards",
                        "Property damage"
                    ],

                    Before =
                    [
                        "Monitor official weather alerts.",
                        "Identify evacuation routes.",
                        "Keep important documents waterproof.",
                        "Prepare emergency food and water."
                    ],

                    During =
                    [
                        "Move to higher ground when safe.",
                        "Follow evacuation orders.",
                        "Avoid moving or standing floodwater.",
                        "Stay away from damaged electrical equipment."
                    ],

                    After =
                    [
                        "Return only when authorities say it is safe.",
                        "Use safe drinking water.",
                        "Avoid damaged buildings.",
                        "Discard food contaminated by floodwater."
                    ],

                    Avoid =
                    [
                        "Do not walk through floodwater.",
                        "Do not drive through flooded roads.",
                        "Do not touch electrical equipment while wet."
                    ]
                },

                // 3. CYCLONE

                new Disaster
                {
                    Id = "cyclone",
                    Name = "Cyclone",
                    Icon = "🌀",

                    Description =
                        "A tropical cyclone is a rotating storm system that can produce destructive winds, heavy rainfall and coastal flooding.",

                    Risks =
                    [
                        "Strong winds",
                        "Storm surges",
                        "Flooding",
                        "Flying debris"
                    ],

                    Before =
                    [
                        "Monitor official cyclone warnings.",
                        "Secure loose outdoor objects.",
                        "Prepare food, water and medicines.",
                        "Identify an official evacuation shelter."
                    ],

                    During =
                    [
                        "Shelter in a sturdy building if instructed.",
                        "Stay away from windows.",
                        "Follow evacuation instructions.",
                        "Remain sheltered until the official all-clear."
                    ],

                    After =
                    [
                        "Avoid fallen power lines.",
                        "Check for injuries.",
                        "Avoid flooded areas.",
                        "Follow local authority instructions."
                    ],

                    Avoid =
                    [
                        "Do not go outside during the cyclone's eye.",
                        "Do not approach damaged power lines.",
                        "Do not ignore evacuation warnings."
                    ]
                },

                // 4. FIRE

                new Disaster
                {
                    Id = "fire",
                    Name = "Fire",
                    Icon = "🔥",

                    Description =
                        "An uncontrolled fire can spread rapidly, producing dangerous heat, smoke and toxic gases.",

                    Risks =
                    [
                        "Burn injuries",
                        "Smoke inhalation",
                        "Property destruction",
                        "Structural damage"
                    ],

                    Before =
                    [
                        "Install and maintain smoke alarms.",
                        "Identify at least two escape routes where possible.",
                        "Avoid overloading electrical outlets.",
                        "Practice a household fire escape plan."
                    ],

                    During =
                    [
                        "Leave the building immediately.",
                        "Stay low if escaping through smoke.",
                        "Use stairs instead of elevators.",
                        "Call emergency services from a safe location."
                    ],

                    After =
                    [
                        "Remain outside the affected building.",
                        "Seek medical care for injuries.",
                        "Follow the fire service's instructions.",
                        "Return only after receiving official clearance."
                    ],

                    Avoid =
                    [
                        "Do not return for personal belongings.",
                        "Do not use water on electrical or cooking-oil fires.",
                        "Do not re-enter a burning building."
                    ]
                },

                // 5. LANDSLIDE

                new Disaster
                {
                    Id = "landslide",
                    Name = "Landslide",
                    Icon = "⛰️",

                    Description =
                        "A landslide is the movement of rock, soil or debris down a slope, often triggered by rainfall or earthquakes.",

                    Risks =
                    [
                        "Buried structures",
                        "Blocked roads",
                        "Falling debris",
                        "Infrastructure damage"
                    ],

                    Before =
                    [
                        "Learn about local landslide hazards.",
                        "Pay attention to unusual ground cracks.",
                        "Monitor heavy rainfall warnings.",
                        "Prepare an evacuation plan."
                    ],

                    During =
                    [
                        "Move away from the landslide path if safe.",
                        "Follow official evacuation instructions.",
                        "Avoid unstable slopes.",
                        "Alert emergency services from a safe location."
                    ],

                    After =
                    [
                        "Stay away from the affected area.",
                        "Watch for additional landslides.",
                        "Report damaged infrastructure.",
                        "Wait for official safety clearance."
                    ],

                    Avoid =
                    [
                        "Do not approach unstable slopes.",
                        "Do not cross fresh landslide debris.",
                        "Do not ignore ground movement warnings."
                    ]
                },

                // 6. HEATWAVE

                new Disaster
                {
                    Id = "heatwave",
                    Name = "Heatwave",
                    Icon = "☀️",

                    Description =
                        "A heatwave is a prolonged period of unusually high temperatures that can threaten human health.",

                    Risks =
                    [
                        "Dehydration",
                        "Heat exhaustion",
                        "Heatstroke",
                        "Increased health complications"
                    ],

                    Before =
                    [
                        "Monitor temperature warnings.",
                        "Keep sufficient drinking water.",
                        "Identify cool indoor locations.",
                        "Plan outdoor activities for cooler hours."
                    ],

                    During =
                    [
                        "Drink water regularly.",
                        "Stay in a cool environment.",
                        "Wear lightweight clothing.",
                        "Seek emergency care and begin cooling if heatstroke is suspected."
                    ],

                    After =
                    [
                        "Continue staying hydrated.",
                        "Rest in a cool environment.",
                        "Check on vulnerable individuals.",
                        "Seek medical help if symptoms persist."
                    ],

                    Avoid =
                    [
                        "Do not leave children or pets in parked vehicles.",
                        "Avoid strenuous activity during extreme heat.",
                        "Do not ignore confusion or fainting."
                    ]
                },

                // 7. LIGHTNING

                new Disaster
                {
                    Id = "lightning",
                    Name = "Lightning",
                    Icon = "⚡",

                    Description =
                        "Lightning is a powerful electrical discharge associated with thunderstorms.",

                    Risks =
                    [
                        "Electrical injuries",
                        "Cardiac arrest",
                        "Burns",
                        "Damage to electrical equipment"
                    ],

                    Before =
                    [
                        "Monitor thunderstorm forecasts.",
                        "Identify safe indoor shelters.",
                        "Plan outdoor activities around weather warnings.",
                        "Prepare emergency communication methods."
                    ],

                    During =
                    [
                        "Enter a substantial building or enclosed hard-top vehicle.",
                        "Stay away from windows.",
                        "Avoid plumbing and corded electrical equipment.",
                        "Remain sheltered until 30 minutes after the last thunder."
                    ],

                    After =
                    [
                        "Check for injuries.",
                        "Call emergency services if someone is struck.",
                        "Provide CPR if needed and you are able.",
                        "Report electrical damage."
                    ],

                    Avoid =
                    [
                        "Do not shelter under isolated trees.",
                        "Do not remain in open fields.",
                        "Do not swim during thunderstorms."
                    ]
                },

                // 8. TSUNAMI

                new Disaster
                {
                    Id = "tsunami",
                    Name = "Tsunami",
                    Icon = "🌊",

                    Description =
                        "A tsunami is a series of large ocean waves commonly caused by underwater earthquakes or other major water displacement.",

                    Risks =
                    [
                        "Coastal flooding",
                        "Powerful currents",
                        "Building destruction",
                        "Loss of essential services"
                    ],

                    Before =
                    [
                        "Identify tsunami evacuation routes.",
                        "Locate higher ground inland.",
                        "Monitor official coastal warnings.",
                        "Practice evacuation procedures."
                    ],

                    During =
                    [
                        "After strong or prolonged coastal earthquake shaking, move to higher ground as soon as shaking stops.",
                        "Evacuate immediately when warned.",
                        "Stay away from beaches.",
                        "Follow official evacuation routes."
                    ],

                    After =
                    [
                        "Wait for the official all-clear.",
                        "Remember that multiple waves may occur.",
                        "Avoid damaged structures.",
                        "Follow emergency service instructions."
                    ],

                    Avoid =
                    [
                        "Do not go to the beach to watch waves.",
                        "Do not return after the first wave.",
                        "Do not ignore natural tsunami warning signs."
                    ]
                }
            };
        }

        // Find a particular disaster using its ID.
        public static Disaster? GetById(string id)
        {
            return GetAll().FirstOrDefault(
                disaster => disaster.Id == id
            );
        }
    }
}
