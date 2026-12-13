using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAProjects.Data.ShowLogger.Entities;

public class SL_VINYL_RECORD
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VINYL_RECORD_ID { get; set; }

    public string ARTIST { get; set; }

    public string ALBUM_TITLE { get; set; }

    public DateTime ReleaseDate { get; set; }

    public DateTime PurchaseDate { get; set; }

    public decimal COST_AMT { get; set; }
}
