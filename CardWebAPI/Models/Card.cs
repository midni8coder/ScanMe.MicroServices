using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CardWebAPI.Models
{
    [Table("card", Schema = "dbo")]
    public class Card
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("card_id")]
        public int CardId { get; set; }
        [Column("card_guid")]
        public string? CardGuid { get; set; }
        [Column("card_type")]
        public CardType CardType { get; set; }
        [Column("is_active")]
        public bool IsActive { get; set; }
        [Column("enable_analytics")]
        public bool EnableAnalytics { get; set; }
    }
    public enum CardType
    {
        MarryMe = 1,
        Services = 2,
        Contact = 3,
        Business = 4,
    }
}
