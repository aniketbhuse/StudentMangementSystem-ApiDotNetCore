namespace StudentMangementSystem.Data;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentMangementSystem.Models;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CityMaster> CityMasters { get; set; }
    public DbSet<CountryMaster> CountryMasters { get; set; }
    public DbSet<StateMaster> StateMasters { get; set; }
    public DbSet<DistrictMaster> DistrictMasters { get;  set; }
    public DbSet<Employees> Employees { get; set; }
    public DbSet<BankDeatails> BankDeatails { get; set; }
}
