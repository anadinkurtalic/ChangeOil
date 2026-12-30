using ChangeOil.Model.Enums;

namespace ChangeOil.Model.Responses
{
    public class ActivityResponse
    {
        public int Id { get; set; }
        public ActivityType Type { get; set; }

        /// <summary>Text in the language of the request, e.g. "Payment of 116 KM (cash) received for repair #2."</summary>
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
