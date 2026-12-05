using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Models.Entity;

[Table("tblBarAvordHamlRizMetre")]
public class clsBarAvordHamlRizMetre:clsBaseEntity
{
    [ForeignKey("BarAvordHaml")]
    public Guid BarAvordHamlId { get; set; }
    public clsBarAvordHaml BarAvordHaml { get; set; }
    [ForeignKey("RizMetreUser")]
    public Guid RizMetreId { get;set; }
    public clsRizMetreUsers RizMetreUser { get; set; }
    // ریزمتره اصلی که باعث ایجاد این حمل شده است
    [ForeignKey(nameof(SourceRizMetreUser))]
    public Guid? SourceRizMetreId { get; set; }

    public clsRizMetreUsers SourceRizMetreUser { get; set; }
}
