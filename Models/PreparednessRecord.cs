
using System.ComponentModel.DataAnnotations;

namespace DisasterReady.Models;

// Database entity.
public class PreparednessRecord
{
    [Required, MaxLength(450)]
    public string UserId { get; set; } = "";

    [Required, MaxLength(50)]
    public string Module { get; set; } = "";

    [Required]
    public string ProtectedData { get; set; } = "";

    public int Completed { get; set; }

    public int Total { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
        = DateTime.UtcNow;
}

// =========================================
// PREPAREDNESS CHECKLIST MODEL
// =========================================

public class ChecklistState
{
    public bool[] Completed { get; set; } = new bool[5];
}

// =========================================
// EMERGENCY KIT MODEL
// =========================================

public class EmergencyKitState
{
    public int HouseholdSize { get; set; } = 1;

    public int PreparationDays { get; set; } = 3;

    public List<string> PreparedItems { get; set; } = new();
}

// =========================================
// FAMILY MEMBER MODEL
// =========================================

public class FamilyMemberState
{
    public string Name { get; set; } = "";

    public string Relationship { get; set; } = "";

    public string Phone { get; set; } = "";

    public string Needs { get; set; } = "";
}

// =========================================
// EMERGENCY CONTACT MODEL
// =========================================

public class EmergencyContactState
{
    public string Name { get; set; } = "";

    public string Relationship { get; set; } = "";

    public string Phone { get; set; } = "";
}

// =========================================
// FAMILY EMERGENCY PLAN MODEL
// =========================================

public class FamilyPlanState
{
    public string HouseholdName { get; set; } = "";

    public string Locality { get; set; } = "";

    public string PrimaryMeetingPoint { get; set; } = "";

    public string AlternativeMeetingPoint { get; set; } = "";

    public string PrimaryRoute { get; set; } = "";

    public string AlternativeRoute { get; set; } = "";

    public string Transportation { get; set; } = "";

    public string SpecialRequirements { get; set; } = "";

    public string PetPlan { get; set; } = "";

    public string AdditionalNotes { get; set; } = "";

    public List<FamilyMemberState> Members { get; set; }
        = new()
        {
            new FamilyMemberState()
        };

    public List<EmergencyContactState> Contacts { get; set; }
        = new()
        {
            new EmergencyContactState()
        };
}
