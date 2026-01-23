using System;

namespace API.Helpers;


//Configurazione al servizio cloudinary
public class CloudinarySetting
{
    public required string CloudName { get; set; }

    public required string ApiKey { get; set; } 

    public required string ApiSecret { get; set; }
}
