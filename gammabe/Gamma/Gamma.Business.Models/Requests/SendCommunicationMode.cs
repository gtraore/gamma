using System.ComponentModel;

namespace Gamma.Business.Models.Requests
{
    public enum SendCommunicationMode
    {
        [Description("All")]
        All = 0,
        [Description("Email")]
        Email = 1,
        [Description("SMS")]
        SMS = 2
    }
}