using System.ComponentModel;

namespace Gamma.Data.Entities.Enums
{
    public enum ReactionType
    {
        [Description("Like")]
        Like = 1,
        [Description("Love")]
        Love = 2,
        [Description("Haha")]
        Haha = 3,
        [Description("Care")]
        Care = 4,
        [Description("Wow")]
        Wow = 5,
        [Description("Sad")]
        Sad = 6,
        [Description("Angry")]
        Angry = 7
    }
}
