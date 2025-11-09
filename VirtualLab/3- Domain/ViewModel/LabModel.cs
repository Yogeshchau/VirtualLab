using System.Text.Json.Serialization;

namespace VirtualLab._3__Domain.ViewModel
{
    public class LabModel
    {

        public Guid id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool RequiresRuntime { get; set; }
        public List<StepModel> Steps { get; set; }

    }

    public class StepModel
    {
        public string Id { get; set; }

        public string Type { get; set; }
        public string Content { get; set; }
        public Guid LabModelId { get; set; }      // Foreign Key

        [JsonIgnore]
        public LabModel? LabModel { get; set; }
    }



}
