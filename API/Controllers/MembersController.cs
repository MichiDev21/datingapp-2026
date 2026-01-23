using System.Security.Claims;
using API.DTOs;
using API.Entities;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    [Authorize]

    public class MembersController (IMemberRepository memberRepository): BaseApiController
    {
        [HttpGet]
        public  async  Task<ActionResult<IReadOnlyList<Member>>> GetMembers()
        {
            return Ok (await memberRepository.GetMembersAsync());
        }

        [HttpGet("{id}")] //localhost:5036/api/members/bob-id
        public async Task<ActionResult<Member>> GetMember(string id)
        {
            var member = await memberRepository.GetMemberByIdAsync(id);

            if(member==null) return NotFound();

            return member;
        }

        [HttpGet("{id}/photos")]  //aggiungiamo "photos" per evitare conflitti con la richiesta sopra.

        public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
        {
            return Ok(await memberRepository.GetPhotoForMemberAsync(id));
        }

        [HttpPut]

        // aggiorna  i dati  di  un membro  (utente)  autenticato.
        // Riceve un  oggetto  MemberUpdateDto dal  client  e aggiorna  solo  i campi  modificati.

        public async Task<ActionResult> UpdateMember(MemberUpdateDto memberUpdateDto)
        {
           var memberId = User.GetMemberId();

           var member = await memberRepository.GetMemberForUpdate(memberId);

           if (member == null) return BadRequest("Could not get member");

           member.DisplayName = memberUpdateDto.Displayname ?? member.DisplayName;
           member.Description = memberUpdateDto.Description ?? member.Description;
           member.City = memberUpdateDto.City ?? member.City;
           member.Country = memberUpdateDto.Country ?? member.Country;

            //restituisce l'oggetto utente con il nome visualizzato aggiornato
           member.User.DisplayName = memberUpdateDto.Displayname ?? member.User.DisplayName; 

           memberRepository.Update(member); // è opzionale

           if(await memberRepository.SaveAllAsync()) return NoContent();

           return BadRequest("Failde to update member");
        }
    }
}