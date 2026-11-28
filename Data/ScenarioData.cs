
namespace DisasterReady.Data
{
    // Represents an individual decision-making stage.
    public record ScenarioStage(
        string Title,
        string Situation,
        string[] Options,
        int CorrectIndex,
        string Explanation
    );

    // Represents a complete disaster scenario.
    public record DisasterScenario(
        string Id,
        string Name,
        string Icon,
        string Description,
        ScenarioStage[] Stages
    );

    // Repository containing all training scenarios.
    public static class ScenarioData
    {
        public static List<DisasterScenario> GetAll()
        {
            return new List<DisasterScenario>
            {
                // =====================================
                // 1. EARTHQUAKE
                // =====================================

                new(
                    "earthquake",
                    "Earthquake",
                    "🌍",
                    "An unexpected earthquake occurs while you are studying at home.",
                    [
                        new(
                            "The ground begins shaking",
                            "You are studying at your desk when the ground suddenly shakes. Objects begin falling from shelves.",
                            [
                                "Run downstairs immediately",
                                "Drop, Cover and Hold On",
                                "Stand beside the window"
                            ],
                            1,
                            "Protect your head and neck and shelter beneath sturdy furniture if available. Running during shaking exposes you to falling objects."
                        ),

                        new(
                            "The shaking stops",
                            "The initial shaking has stopped. You notice structural damage and a clear staircase leading outside.",
                            [
                                "Use the elevator",
                                "Ignore the building damage",
                                "Leave carefully using the safe staircase"
                            ],
                            2,
                            "Avoid damaged structures and elevators. Remain alert for aftershocks while leaving through a safe exit."
                        ),

                        new(
                            "Reaching safety",
                            "You reach an open area. Your laptop and other belongings are still inside the damaged building.",
                            [
                                "Remain outside and follow official instructions",
                                "Return immediately for your belongings",
                                "Wait beside a damaged wall"
                            ],
                            0,
                            "Do not re-enter damaged buildings until authorities confirm that it is safe."
                        )
                    ]
                ),

                // =====================================
                // 2. FLOOD
                // =====================================

                new(
                    "flood",
                    "Flood",
                    "🌊",
                    "Continuous rainfall causes rising water levels in your neighbourhood.",
                    [
                        new(
                            "An evacuation warning arrives",
                            "Authorities issue an evacuation order because nearby rivers are overflowing.",
                            [
                                "Wait until water enters your home",
                                "Ignore the warning",
                                "Follow the official evacuation instructions"
                            ],
                            2,
                            "Early evacuation reduces exposure to rapidly rising water and blocked escape routes."
                        ),

                        new(
                            "Your route is flooded",
                            "While evacuating, you discover that your usual road is covered by floodwater.",
                            [
                                "Turn back and find a safe alternative",
                                "Walk through the floodwater",
                                "Drive through slowly"
                            ],
                            0,
                            "Floodwater can conceal dangerous currents, debris and damaged roads. Never attempt to cross it."
                        ),

                        new(
                            "Returning home",
                            "The rain has stopped, but authorities have not yet confirmed that your neighbourhood is safe.",
                            [
                                "Return immediately",
                                "Remain in a safe location until clearance",
                                "Enter flooded buildings to inspect them"
                            ],
                            1,
                            "Flood hazards can remain after rainfall stops. Wait for official clearance before returning."
                        )
                    ]
                ),

                // =====================================
                // 3. CYCLONE
                // =====================================

                new(
                    "cyclone",
                    "Cyclone",
                    "🌀",
                    "A powerful tropical cyclone is approaching your coastal community.",
                    [
                        new(
                            "Cyclone warning",
                            "Official weather services warn that a severe cyclone is approaching. There is still time to prepare safely.",
                            [
                                "Secure loose objects and prepare supplies",
                                "Ignore the warning",
                                "Visit the beach"
                            ],
                            0,
                            "Preparing supplies and securing outdoor objects before dangerous winds arrive helps reduce risks. Follow evacuation orders if issued."
                        ),

                        new(
                            "Strong winds arrive",
                            "Authorities have instructed you to shelter in a sturdy building. Strong winds are hitting the windows.",
                            [
                                "Stand on the balcony",
                                "Watch the storm beside a glass window",
                                "Move to an interior room away from windows"
                            ],
                            2,
                            "Interior rooms reduce exposure to shattered glass and flying debris."
                        ),

                        new(
                            "Temporary calm",
                            "The winds suddenly become calm as the cyclone's eye passes over your area.",
                            [
                                "Go outside to inspect the damage",
                                "Remain sheltered until the official all-clear",
                                "Begin repairing the roof"
                            ],
                            1,
                            "The calm inside a cyclone's eye is temporary. Dangerous winds may return."
                        )
                    ]
                ),

                // =====================================
                // 4. FIRE
                // =====================================

                new(
                    "fire",
                    "Fire",
                    "🔥",
                    "A smoke alarm activates inside your residential building.",
                    [
                        new(
                            "The smoke alarm sounds",
                            "You notice smoke inside your home. A clear exit route is available.",
                            [
                                "Collect your expensive belongings",
                                "Leave immediately using the safe exit",
                                "Hide inside a cupboard"
                            ],
                            1,
                            "Prioritise immediate evacuation. Do not delay your escape to collect possessions."
                        ),

                        new(
                            "Choosing an exit",
                            "You reach a corridor with a safe staircase and an elevator.",
                            [
                                "Use the safe staircase",
                                "Take the elevator",
                                "Wait for the smoke to disappear"
                            ],
                            0,
                            "Elevators may become unsafe during fires. Use a clear, safe staircase."
                        ),

                        new(
                            "Outside the building",
                            "You reach your outdoor meeting point. A family member suggests returning for important documents.",
                            [
                                "Return to collect the documents",
                                "Stand near the burning entrance",
                                "Stay outside and call emergency services"
                            ],
                            2,
                            "Once outside, remain outside. Call emergency services from safety and tell responders if anyone may still be inside."
                        )
                    ]
                ),

                // =====================================
                // 5. LANDSLIDE
                // =====================================

                new(
                    "landslide",
                    "Landslide",
                    "⛰️",
                    "Heavy rainfall creates unstable ground near a hillside community.",
                    [
                        new(
                            "Warning signs appear",
                            "After prolonged rainfall, new cracks appear in the ground near your home.",
                            [
                                "Ignore the cracks",
                                "Inspect the unstable slope closely",
                                "Move away from the hazard and notify authorities"
                            ],
                            2,
                            "New cracks may indicate ground movement. Keep away from unstable areas and seek official guidance."
                        ),

                        new(
                            "An evacuation order",
                            "Authorities identify a landslide risk and direct residents to evacuate using a designated safe route.",
                            [
                                "Follow the designated evacuation route",
                                "Take a shortcut across the unstable slope",
                                "Remain at home despite the warning"
                            ],
                            0,
                            "Follow official evacuation instructions and avoid unstable slopes."
                        ),

                        new(
                            "The landslide ends",
                            "A landslide has blocked a road, and the debris appears to have stopped moving.",
                            [
                                "Climb over the debris",
                                "Stay away and report the blocked road",
                                "Approach the unstable hillside"
                            ],
                            1,
                            "Additional ground movement may occur. Avoid landslide debris until authorities assess the area."
                        )
                    ]
                ),

                // =====================================
                // 6. HEATWAVE
                // =====================================

                new(
                    "heatwave",
                    "Heatwave",
                    "☀️",
                    "Your city experiences several days of dangerously high temperatures.",
                    [
                        new(
                            "Extreme heat warning",
                            "An official heatwave warning is issued. You had planned strenuous outdoor exercise at midday.",
                            [
                                "Exercise outdoors as usual",
                                "Reschedule exercise and remain in a cool place",
                                "Wear heavier clothing"
                            ],
                            1,
                            "Avoid strenuous outdoor activity during extreme heat and maintain adequate hydration."
                        ),

                        new(
                            "A medical emergency",
                            "Someone nearby becomes confused and collapses after prolonged exposure to extreme heat.",
                            [
                                "Wait for the person to recover alone",
                                "Encourage the person to continue walking",
                                "Call emergency services and begin cooling"
                            ],
                            2,
                            "Suspected heatstroke requires urgent medical care and immediate cooling. Do not give fluids to an unconscious person."
                        ),

                        new(
                            "Checking vulnerable people",
                            "An elderly neighbour lives alone during the heatwave.",
                            [
                                "Check on their wellbeing and access to cooling",
                                "Assume they do not need assistance",
                                "Encourage them to sit outdoors at midday"
                            ],
                            0,
                            "Older adults and people with certain health conditions may be more vulnerable to extreme heat."
                        )
                    ]
                ),

                // =====================================
                // 7. LIGHTNING
                // =====================================

                new(
                    "lightning",
                    "Lightning",
                    "⚡",
                    "A thunderstorm develops while you are playing outdoors.",
                    [
                        new(
                            "Thunder is heard",
                            "You hear thunder while playing in an open field. A substantial building is nearby.",
                            [
                                "Shelter beneath an isolated tree",
                                "Continue playing",
                                "Immediately enter the substantial building"
                            ],
                            2,
                            "Thunder indicates a lightning risk. Seek substantial indoor shelter promptly."
                        ),

                        new(
                            "Sheltering indoors",
                            "You are now indoors while lightning continues outside.",
                            [
                                "Take a shower",
                                "Stay away from plumbing and windows",
                                "Use a corded telephone"
                            ],
                            1,
                            "Lightning can travel through plumbing and electrical systems. Avoid contact with these during thunderstorms."
                        ),

                        new(
                            "The storm becomes quiet",
                            "The last thunder was heard ten minutes ago. Your friends want to resume outdoor activities.",
                            [
                                "Wait at least 30 minutes after the last thunder",
                                "Return outside immediately",
                                "Wait beneath a nearby tree"
                            ],
                            0,
                            "Remain in safe shelter for at least 30 minutes after the last thunder. Restart the waiting period if thunder returns."
                        )
                    ]
                ),

                // =====================================
                // 8. TSUNAMI
                // =====================================

                new(
                    "tsunami",
                    "Tsunami",
                    "🌊",
                    "A strong earthquake occurs near a coastal town.",
                    [
                        new(
                            "Coastal earthquake",
                            "You experience strong and prolonged ground shaking near the coast.",
                            [
                                "Protect yourself during shaking, then evacuate inland or uphill",
                                "Go to the beach after the shaking",
                                "Wait beside the ocean"
                            ],
                            0,
                            "Strong or prolonged coastal shaking can be a natural tsunami warning. Protect yourself during shaking, then evacuate promptly."
                        ),

                        new(
                            "An unusual sea movement",
                            "While evacuating, you notice that the sea has withdrawn unusually far from the shoreline.",
                            [
                                "Approach the exposed seabed",
                                "Continue towards the designated safe area",
                                "Return to the beach to take photographs"
                            ],
                            1,
                            "Unusual withdrawal of seawater can signal tsunami danger. Continue moving away from the coast."
                        ),

                        new(
                            "After the first wave",
                            "You are safely inland. Someone reports that the first tsunami wave has already passed.",
                            [
                                "Return to the shoreline",
                                "Enter damaged coastal buildings",
                                "Remain in safety until official clearance"
                            ],
                            2,
                            "A tsunami may involve several waves over an extended period. Wait for authorities to confirm that returning is safe."
                        )
                    ]
                )
            };
        }

        // Find a scenario by its unique ID.
        public static DisasterScenario? GetById(string id)
        {
            return GetAll().FirstOrDefault(
                scenario => scenario.Id == id
            );
        }
    }
}
