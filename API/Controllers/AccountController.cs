using System;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Text;
using API.Data;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

public class AccountController(UserManager<AppUser> userManager, ITokenService tokenService) : BaseApiController
{

    [HttpPost("register")] // api/account/register
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {

        var user = new AppUser
       {
           DisplayName = registerDto.DisplayName,
           Email= registerDto.Email,
           UserName = registerDto.Email,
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

       var result = await userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("identity", error.Description);
            }

            return ValidationProblem();
        }

       await userManager.AddToRoleAsync(user, "Member");

       await SetRefreshTokenCookie(user);

       return await user.ToDto(tokenService);
    }

    //metodo per il login user, ActionResult ci consente di specificare il tipo di oggetto che restiruiremo
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await userManager.FindByEmailAsync(loginDto.Email);

        if(user == null) return Unauthorized("Invalid email adress");

        var result = await userManager.CheckPasswordAsync(user, loginDto.Password); 

        if (!result) return Unauthorized("Invalid password");

        await SetRefreshTokenCookie(user);

        return await user.ToDto(tokenService);
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<UserDto>> RefreshToken()
    {
        var refreshToken = Request.Cookies["refresh-Token"];
        if (refreshToken == null) return NoContent();

        var user = await userManager.Users
            .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken
                && x.RefreshTokenExpiry > DateTime.UtcNow);
        
        if(user == null) return Unauthorized();

        await SetRefreshTokenCookie(user);

        return await user.ToDto(tokenService);
    }

    private async Task SetRefreshTokenCookie(AppUser user)
    {
        var refreshToken = tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await userManager.UpdateAsync(user);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refresh-token", refreshToken, cookieOptions);
    }

    [Authorize]
    [HttpPost("logout")]
    
    public async Task<ActionResult> Logout()
    {
       await userManager.Users

       //Questo metodo cancellerà effettivamente il token di aggiornamento e scadenza.
        .Where(x => x.Id == User.GetMemberId())
        .ExecuteUpdateAsync(setters => setters
            .SetProperty(x => x.RefreshToken, _ => null)
            .SetProperty(x => x.RefreshTokenExpiry, _ => null)
            );

        
       Response.Cookies.Delete("refresh-token");

       return Ok();
    }

}