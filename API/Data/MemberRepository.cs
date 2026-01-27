using System;
using API.Entities;
using API.Helpers;
using API.Interfaces;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class MemberRepository(AppDbContext context) : IMemberRepository
{
    public  async Task<Member?> GetMemberByIdAsync(string id)
    {
        return await context.Members.FindAsync(id); 
    }

    public  async Task<Member?> GetMemberForUpdate(string id)
    {
        return await context.Members  //query al db
        .Include( x => x.User)
        .Include( x => x.Photos)
        .SingleOrDefaultAsync( x=> x.id == id);

       // Recupera  un membro  dal  database tramite  il  suo id,  includendo  anche l’entità  collegata  User e
       // Restituisce il  membro  trovato oppure  null.
    }

    public async Task<PaginatedResult<Member>> GetMembersAsync(MemberParams memberParams)
    {
        var query = context.Members.AsQueryable();

        query = query.Where(x => x.id != memberParams.CurrentMemberId);

        if(memberParams.Gender != null)
        {
            query = query.Where(x => x.Gender == memberParams.Gender);
        }

        var minDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-memberParams.MaxAge -1));
        var maxDob = DateOnly.FromDateTime(DateTime.Today.AddYears(-memberParams.MaxAge ));

        // query= query.Where(x => x.DateOfBirth >= minDob && x.DateOfBirth <= maxDob );

        query = memberParams.Orderby switch
        {
            "created" => query.OrderByDescending( x => x.Created),
            _ => query.OrderByDescending(x=> x.LastActive)
        };

        return await PaginationHelper.CreateAsync(query, 
            memberParams.PageNumber, memberParams.PageSize);
    }

    public async Task<IReadOnlyList<Photo>> GetPhotoForMemberAsync(string memberId)
    {
        return await context.Members  //rappresenta la query di base su tutti i membri
        .Where(x => x.id == memberId) //da tutti i members, prendi solo quello o quelli con l'id specificato
        .SelectMany(x => x.Photos)    //prende tutte le foto di tutti quei membri e le mette in un'unica sequenza di foto
        .ToListAsync();               //la query viene effettivamente mandata al db.
    }

    // public async Task<bool> SaveAllAsync()
    // {
    //     return await context.SaveChangesAsync()>0; //significa che qualcosa o più cose sono state salvate nel nostro db.
    // }

    public void Update(Member member)
    {
        context.Entry(member).State = EntityState.Modified; //opzionale, stiamo solo aggiornando 
                                                            // il tracciamento dell'entità per dire che qualcosa è stato modificato
    }

}