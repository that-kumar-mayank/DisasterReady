
namespace DisasterReady.Models
{
    public class Disaster
    {
        public string Id { get; set; } = "";

        public string Name { get; set; } = "";

        public string Icon { get; set; } = "";

        public string Description { get; set; } = "";

        public string[] Risks { get; set; } = [];

        public string[] Before { get; set; } = [];

        public string[] During { get; set; } = [];

        public string[] After { get; set; } = [];

        public string[] Avoid { get; set; } = [];
    }
}
