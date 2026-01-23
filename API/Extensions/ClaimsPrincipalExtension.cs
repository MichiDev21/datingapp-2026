using System;
using System.Security.Claims;

namespace API.Extensions;

//Metodo  di  estensione per  ClaimsPrincipal  che restituisce  l’ID  dell’utente dal  token  JWT.
//Se il  claim  NameIdentifier non  esiste,  lancia un’eccezione.

public static class ClaimsPrincipalExtension
{
    public static string GetMemberId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? throw new Exception("Cannot get memberIf from token");

    }
}