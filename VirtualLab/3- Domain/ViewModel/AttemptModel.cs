using System.Text.Json.Serialization;

namespace VirtualLab._3__Domain.ViewModel
{
    public class AttemptModel
    {

        public Guid id { get; set; }          // SAME ID from frontend
        public Guid labid { get; set; }
        public DateTime startedAt { get; set; }
        public string status { get; set; }
        public int score { get; set; }
        public List<ProgressModel> progress { get; set; }

    }

    public class ProgressModel
    {
        public Guid id { get; set; }
        public Guid stepid { get; set; }
        public string answer { get; set; }
        public bool correct { get; set; }

        public Guid AttemptId { get; set; }        // foreign key

        [JsonIgnore]             // JSON se ignore hoga
        public AttemptModel? Attempt { get; set; }


    }


}
