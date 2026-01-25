using System;
using API.Entities;
using API.Helpers;

namespace API.Interfaces;

public interface ILikesRepository
{
    Task<MemberLike?> GetMemberLike(string sourceMemberId, string targetMemberId);
    
    //elenco degli utenti a cui l'utente corrente ha messo mi piace o è stato messo mi piace reciproci 
    Task<PaginatedResult<Member>> GetMemberLikes(LikesParams likesParams );

    //elenco degli Id dei membri che sono piaciuti all'utente corrente 
    Task<IReadOnlyList<string>> GetCurrentMemberLikeIds(string memberId);
    
    //Metodo per cancellare like 
    void DeleteLike(MemberLike like);

    void AddLike(MemberLike like);

    Task<bool> SaveAllChanges();
}
