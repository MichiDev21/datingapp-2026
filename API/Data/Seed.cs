using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using API.DTOs;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUsers(UserManager<AppUser> userManager)
    {
        if (await userManager.Users.AnyAsync()) return; //verifichiamo se ci sono già degli utenti nel db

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

           
            
            var user = new AppUser
            {
                Id = member.id,
                Email = member.Email,
                UserName = member.Email,
                DisplayName= member.DisplayName,
                ImageUrl = member.ImageUrl,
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

            var result = await userManager.CreateAsync(user, "Pa$$w0rd");
            if (!result.Succeeded)
            {
                Console.WriteLine(result.Errors.First().Description);
            }
            await userManager.AddToRoleAsync(user, "Member");
        }

        var admin = new AppUser
        {
            UserName = "admin@test.com",
            Email = "admin@test.com",
            DisplayName = "Admin"
        };

        await userManager.CreateAsync(admin, "Pa$$w0rd");
        await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);

        
        

    }
}