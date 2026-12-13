using System.ComponentModel.DataAnnotations.Schema;

namespace OAProjects.Data.ShowLogger.Entities;

public class SL_VINYL_RECORD
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VINYL_RECORD_ID { get; set; }

    public int USER_ID { get; set; }

    public string ARTIST { get; set; }

    public string ALBUM_TITLE { get; set; }

    public DateTime? RELEASE_DATE { get; set; }

    public DateTime? PURCHASE_DATE { get; set; }

    public decimal? COST_AMT { get; set; }

    public string? NOTES { get; set; }
}
