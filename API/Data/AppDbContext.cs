using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;


public class AppDbContext(DbContextOptions options) : DbContext (options)
{
    public DbSet<AppUser> Users { get; set; }

    public DbSet <Member> Members { get; set; }

    public DbSet <Photo> Photos { get; set; }

    //si usa quando si vuole sovrascrivere o configurare le funzionalità di EF
    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);

        //convertiamo la data e ora in versione UTC
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }
            }   
        }
    }


}
