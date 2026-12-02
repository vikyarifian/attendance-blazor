using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceBlazor.Models;

[Table("absensi_records")]
public class AbsensiRecord
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("employee_id")]
    public Guid EmployeeId { get; set; }

    [Column("tanggal")]
    public DateTime Tanggal { get; set; } = DateTime.Today;

    [Column("jam_masuk")]
    public DateTime? JamMasuk { get; set; }

    [Column("jam_keluar")]
    public DateTime? JamKeluar { get; set; }

    [Column("status")]
    public string Status { get; set; } = "Hadir";

    [Column("keterangan")]
    public string Keterangan { get; set; } = string.Empty;
}
