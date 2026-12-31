using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum CommunicationStatus
    {
        [Description("Pending")]
        Pending = 1,
        [Description("Sent")]
        Sent = 2,
        [Description("MissingContactInfo")]
        MissingContactInfo = 3,
        [Description("SendError")]
        SendError = 4
    }
}
