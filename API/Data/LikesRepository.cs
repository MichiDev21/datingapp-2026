using System;
using API.Entities;
using API.Helpers;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class LikesRepository(AppDbContext context): ILikesRepository
{
    public void AddLike(MemberLike like)
    {
       context.Likes.Add(like);
    }

    public void DeleteLike(MemberLike like)
    {
        context.Likes.Remove(like);
    }


    //interroghiamo la nostra tabella dei preferiti in base all'id del membro di origine
    //stiamo selezionando l'id del membro a cui è stato messo like,
    //infine lo produciamo in un elenco , che sarà un elenco di stringhe
    public async Task<IReadOnlyList<string>> GetCurrentMemberLikeIds(string memberId)
    {
        return await context.Likes
            .Where(x => x.SourceMemberId == memberId) 
            .Select(x => x.TargetMemberId)
            .ToListAsync();
    }


     
    public  async Task<MemberLike?> GetMemberLike(string sourceMemberId, string targetMemberId)
    {
       return await context.Likes.FindAsync(sourceMemberId, targetMemberId);
    }

    public async Task<PaginatedResult<Member>> GetMemberLikes(LikesParams likesParams)
    {
        var query = context.Likes.AsQueryable();
        IQueryable<Member> result;

        switch (likesParams.Predicate)
        {
            case "liked":
                result = query
                    .Where( like => like.SourceMemberId == likesParams.MemberId) //lista di utenti che sono piaciuti all'utente corrente
                    .Select(like => like.TargetMember);
                break;
            case "likedby":
                result = query
                    .Where( like=> like.TargetMemberId == likesParams.MemberId) //lista di utenti che hanno messo like all'utente corrente
                    .Select(like => like.SourceMember);
                break;
            default: //mutual , qui andiamo a vedere i like reciproci 
                var likeIds =await GetCurrentMemberLikeIds(likesParams.MemberId);

                result = query
                    .Where(x => x.TargetMemberId == likesParams.MemberId 
                        && likeIds.Contains(x.SourceMemberId))
                    .Select(x=> x.SourceMember);
                break;
                    
        }

        return await PaginationHelper.CreateAsync(result,
        likesParams.PageNumber, likesParams.PageSize);
    }

    // public async Task<bool> SaveAllChanges()
    // {
    //     return await context.SaveChangesAsync() > 0;
    // }
}
