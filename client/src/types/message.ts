export type Message = {
content: any
    id : string
    senderId : string
    senderDisplayName : string
    senderImageUrl : string
    recipientId : string
    recipientDisplayName : string
    recipientImageUrl : string
    context : string
    dateRead?: string
    messageSent : string
    currentUserSender? :  boolean
}