using System;

namespace API.DTOs;

public class MemberUpdateDto
{
    public string? Displayname { get; set; }

    public string? Description { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }
}