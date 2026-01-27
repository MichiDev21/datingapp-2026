using System;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

//la nostra unit of work sarà responsabile dell'inizializzazione del repository che stiamo usando all'interno
// dei nostri controllori, è responsabile del coordinamento delle operazioni del repository all'interno 
//di una singola transazione.
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{

    private IMemberRepository? _memberRepository;
    private IMessageRepository? _messageRepository;
    private ILikesRepository? _likesRepository;

    public IMemberRepository MemberRepository => _memberRepository 
        ??= new MemberRepository(context);

    public IMessageRepository MessageRepository =>  _messageRepository 
        ??= new MessageRepository(context);

    public ILikesRepository LikesRepository => _likesRepository 
        ??= new LikesRepository(context);

    public async Task<bool> Complete()
    {
        try
        {
            return await context.SaveChangesAsync() > 0;  //controlliamo se effettivamente qualcosa è stato modificato nel db
        }
        catch (DbUpdateException ex)
        {
           throw new Exception("An error occured while saving changes", ex);
        }
    }

    public bool HasChanges()
    {
        return context.ChangeTracker.HasChanges(); //con questo metodo saremo in grado di verificare se EF ha tracciato delle modifiche
    }
}
