using System;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Text;
using API.Data;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

public class AccountController(AppDbContext context, ITokenService tokenService) : BaseApiController
{

    [HttpPost("register")] // api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {

        if( await EmailExist(registerDto.Email)) return BadRequest ("Email taken");

       using var hmac = new HMACSHA512();  //using garantisce che l'oggetto venga eliminato dopo l'utilizzo. 

       var user = new AppUser
       {
           DisplayName = registerDto.DisplayName,
           Email= registerDto.Email,
           PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password)), //computehash è un metodo di calcolo 
           PasswordSalt = hmac.Key,
           Member = new Member
           {
               DisplayName = registerDto.DisplayName,
               Gender = registerDto.Gender,
               City = registerDto.City,
               Country = registerDto.Country,
               DateOfBirth = registerDto.DateOfBirth
               
           }
       };

       //Aggiunta utente al db

       context.Users.Add(user); //Questo metodo traccia ciò che sta accadendo a questa entità.
       await context.SaveChangesAsync(); //Questo metodo salva nel db le modifiche tracciate.

       return user.ToDto(tokenService);
    }

    //metodo per il login user, ActionResult ci consente di specificare il tipo di oggetto che restiruiremo
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await context.Users.SingleOrDefaultAsync(x=> x.Email == loginDto.Email);

        if(user == null) return Unauthorized("Invalid email adress");

        using var hmac= new HMACSHA512(user.PasswordSalt);

        var computehash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

        for(var i= 0; i < computehash.Length; i++)
        {
            if (computehash[i] != user.PasswordHash[i]) return Unauthorized("Invalid Password");
        }

        return user.ToDto(tokenService);
    }

    private async Task<bool> EmailExist (string email)
    {
        return await context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
        // Controllo senza distinzione tra maiuscuole e minuscole sull'email.
    }

    
}