using System;
using API.DTOs;
using API.Entities;
using API.interfaces;

namespace API.Extensions;

public static class AppUserExtensions
{
    public  static async  Task<UserDto> ToDto (this AppUser user, ITokenService tokenService)
    {
        return new UserDto
        {
             id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email!,
            ImageUrl = user.ImageUrl,
            Token = await tokenService.CreateTokenAsync(user)
        };
    }
}