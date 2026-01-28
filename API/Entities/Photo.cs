using System;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace API.Entities;

public class Photo
{
    public int id { get; set; }

    public required string Url { get; set; }

    public string? PublicId { get; set; } //ci serve per la piattaforma cloud delle foto.

    //Navigation property

    [JsonIgnore]

    public Member Member {get; set;} = null!;

    public string MemberId { get; set; } = null!;
    public bool IsApproved { get; internal set; }
}