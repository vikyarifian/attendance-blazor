using Microsoft.EntityFrameworkCore;
using AttendanceBlazor.Models;

namespace AttendanceBlazor.Data;

public class AttendanceDbContext : DbContext
{
    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<AbsensiRecord> AbsensiRecords { get; set; } = null!;
}
