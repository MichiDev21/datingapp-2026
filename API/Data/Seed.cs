using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using API.DTOs;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUsers(AppDbContext context)
    {
        if (await context.Users.AnyAsync()) return; //verifichiamo se ci sono già degli utenti nel db

        var memberData = await File.ReadAllTextAsync("Data/UserSeedData.json"); 
        // con await diremo "attendi il file", async di lettura,
        //di tutto il testo dall'oggetto al file e infine prendiamo i dati dei membri dal file JSON.

        var members=JsonSerializer.Deserialize<List<SeedUserDto>>(memberData);

        if (members == null)
        {
            Console.WriteLine("No members in seed data");
            return;
        }

        

        foreach (var member in members)
        {

            using var hmac= new HMACSHA512();
            
            var user = new AppUser
            {
                id = member.id,
                Email = member.Email,
                DisplayName= member.DisplayName,
                ImageUrl = member.ImageUrl,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("Pa$$w0rd")),
                PasswordSalt = hmac.Key,
                Member = new Member
                {
                   id = member.id,
                   DisplayName = member.DisplayName,
                   Description = member.Description,
                   DateOfBirth = member.DateOfBirth,
                   ImageUrl = member.ImageUrl,
                   Gender = member.Gender,
                   City = member.City,
                   Country = member.Country,
                   LastActive = member.LastActive,
                   Created = member.Created


                }

            };

            user.Member.Photos.Add(new Photo
            {
                Url = member.ImageUrl!,
                MemberId = member.id

            });

            context.Users.Add(user);
        }

        await context.SaveChangesAsync();
        

    }
}