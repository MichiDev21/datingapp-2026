using System;

namespace API.Interfaces;

public interface IUnitOfWork
{
    IMemberRepository MemberRepository {get;}

    IMessageRepository MessageRepository {get;}

    ILikesRepository LikesRepository {get;}

    Task<bool>Complete(); //lo useremo per salvare le modifiche

    bool HasChanges(); // lo useremo per controllare i cambiamenti in EF e vedere se ci sono modifiche
                       // prima di tentare di salvare qualcosa nel db.
}
