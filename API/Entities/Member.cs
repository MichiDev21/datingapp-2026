using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace API.Entities;

public class Member
{
    public string id { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string? ImageUrl { get; set; }

    public required  string DisplayName { get; set; } 

    public DateTime Created  { get; set; } = DateTime.UtcNow; //imposto l'ora della data a quella attuale

    public DateTime LastActive { get; set; } = DateTime.UtcNow;

    public required string Gender { get; set; }

    public string? Description { get; set; }

    public required string City  { get; set; }

    public required string Country { get; set; }

    //Navigation property
    [JsonIgnore] //l'elenco foto non verrà restituito , anche se non ci sono foto da restituire

    public List<Photo> Photos {get; set;} = [];

    [JsonIgnore]
    public List<MemberLike> LikedByMembers { get; set; } = []; //elenco di utenti a cui sono piaciuti altri utenti

    [JsonIgnore]
    public List<MemberLike> LikedMembers { get; set; } = []; //elenco degli utenti che piacciono a quello corrente

    [JsonIgnore]
    public List<Message> MessagesSent { get; set; } =[];
    
    [JsonIgnore]
    public List<Message> MessagesReceived { get; set; } =[];

    [JsonIgnore]
    [ForeignKey(nameof(id))] //l'id è la chiave esterna per i membri.
    public AppUser User { get; set; } = null!;
     //grazie a questa saremo in grado di navigare dal nostro oggetto membro in EF all'utente
    //perchè sarà collegato.
}
