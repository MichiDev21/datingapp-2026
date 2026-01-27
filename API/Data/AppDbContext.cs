using System;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;


public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser> (options)
{
    public DbSet <Member> Members { get; set; }

    public DbSet <Photo> Photos { get; set; }

    public DbSet <MemberLike> Likes { get; set;}

    public DbSet <Message> Messages {get; set;}

    public DbSet <Group> Groups {get; set;}

    public DbSet<Connection> Connections { get; set; }

    //si usa quando si vuole sovrascrivere o configurare le funzionalità di EF
    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        base.OnModelCreating(modelBuilder);

       
         modelBuilder.Entity<Message>()
            .HasOne( x => x.Recipient)
            .WithMany( m => m.MessagesReceived)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
            .HasOne( x => x.Sender)
            .WithMany( m => m.MessagesSent)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MemberLike>()
            .HasKey(x => new {x.SourceMemberId, x.TargetMemberId});

        //un membro sorgente può avere molti membri collegati, la chiave esterna sarà l'id 
        //del membro di origine, se si cancella il membro sorgente, questo si ripercuoterà a cascata
        //sulle tabelle dei membri
        modelBuilder.Entity<MemberLike>()
            .HasOne(s => s.SourceMember)
            .WithMany(t => t.LikedMembers)
            .HasForeignKey(s => s.SourceMemberId)
            .OnDelete(DeleteBehavior.Cascade);

         modelBuilder.Entity<MemberLike>()
            .HasOne(s => s.TargetMember)
            .WithMany(t => t.LikedByMembers)
            .HasForeignKey(s => s.TargetMemberId)
            .OnDelete(DeleteBehavior.NoAction);

        //convertiamo la data e ora in versione UTC
        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

         //convertiamo la data e ora in versione UTC
        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null
        );

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }

                else if (property.ClrType == typeof (DateTime?))
                {
                    property.SetValueConverter(nullableDateTimeConverter);
                }
            }   
        }
    }


}
