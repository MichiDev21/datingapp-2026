using System;
using API.DTOs;
using API.Entities;
using API.Helpers;


namespace API.Interfaces;

public interface IMessageRepository
{
    void AddMessage (Message message);
    
    void DeleteMessage (Message message);

    Task<Message?> GetMessage(string messageId);

    Task<PaginatedResult<MessageDto>> GetMessagesForMember(MessageParams messageParams);

    //Vogliamo essere in grado di accedere ai messaggi privati tra due utenti,
    //in modo da avere un sistema di chat tra loro 
    Task<IReadOnlyList<MessageDto>> GetMessageThread(string currentMemberId, string recipientId);

    Task<bool> SaveAllAsync();



}
