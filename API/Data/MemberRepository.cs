using System;
using API.Entities;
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

    public async Task<IReadOnlyList<Member>> GetMembersAsync()
    {
        return await context.Members
        .Include(x => x.Photos)
        .ToListAsync();
    }

    public async Task<IReadOnlyList<Photo>> GetPhotoForMemberAsync(string memberId)
    {
        return await context.Members  //rappresenta la query di base su tutti i membri
        .Where(x => x.id == memberId) //da tutti i members, prendi solo quello o quelli con l'id specificato
        .SelectMany(x => x.Photos)    //prende tutte le foto di tutti quei membri e le mette in un'unica sequenza di foto
        .ToListAsync();               //la query viene effettivamente mandata al db.
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0; //significa che qualcosa o più cose sono state salvate nel nostro db.
    }

    public void Update(Member member)
    {
        context.Entry(member).State = EntityState.Modified; //opzionale, stiamo solo aggiornando 
                                                            // il tracciamento dell'entità per dire che qualcosa è stato modificato
    }

}