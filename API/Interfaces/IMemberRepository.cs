//creiamo i metodi che supporteremo o le firme dei metodi che supporteremo.

using System;
using API.Entities;
using API.Helpers;

namespace API.Interfaces;

public interface IMemberRepository
{
    void Update(Member member );

    Task<bool> SaveAllAsync();

    Task<PaginatedResult<Member>> GetMembersAsync(MemberParams memberParams); //restituisce un elenco di membri di sola lettura.

    Task<Member?> GetMemberByIdAsync(string id); //metodo che restituisce i membri.

    Task<IReadOnlyList<Photo>> GetPhotoForMemberAsync(string memberId); //restiruisce un elenco di foto dei membri.

    Task<Member?> GetMemberForUpdate(string id);






}