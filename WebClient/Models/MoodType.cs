using Core.Enum;
using MudBlazor;

namespace WebClient.Models
{
    public class MoodType
    {
        public bool IsSelected { get; set; } = false;
        public LevelSatisfactionType Type { get; set; }
        public string Icon { get; set;}
        
        public LevelSatisfactionType GetSelectedMood()
        {
            if(IsSelected){
                return Type;
            }
            return LevelSatisfactionType.Good;
        }
        public static string SetIconByEnum(LevelSatisfactionType type)
        {
            switch (type)
            {
                case LevelSatisfactionType.VeryGood:
                {
                    return Icons.Material.Filled.Favorite;
                }
                case LevelSatisfactionType.Good:
                {
                    return Icons.Material.Filled.Mood;

                }
                case LevelSatisfactionType.Fair:
                {
                    return Icons.Material.Filled.ThumbUp;

                }
                case LevelSatisfactionType.Poor:
                {
                    return Icons.Material.Filled.SentimentDissatisfied;

                }
                case LevelSatisfactionType.VeryPoor:
                {
                    return Icons.Material.Filled.SentimentVeryDissatisfied;
                }
                default:
                {
                    return Icons.Material.Filled.Mood;
                }
            }
        }
    }
}
