import { Component, computed, inject, input } from '@angular/core';
import { Member } from '../../../types/member';
import { RouterLink } from "@angular/router";
import { AgePipe } from '../../../core/pipes/age-pipe';
import { LikesService } from '../../../core/services/likes-service';
import { PresenceService } from '../../../core/services/presence-service';

@Component({
  selector: 'app-member-card',
  imports: [RouterLink, AgePipe],
  templateUrl: './member-card.html',
  styleUrl: './member-card.css',
})
export class MemberCard {
  private likeService = inject(LikesService);
  private presenceService = inject(PresenceService);
  member = input.required<Member>(); //rendo il member pubblico 
  //proprietà creata per vedere se all'utente corrente è piaciuto l'utente della scheda membro che stiamo
  //guardando
  protected hasLiked = computed(() => this.likeService.likeIds().includes(this.member().id));
  protected isOnline = computed(() => 
    this.presenceService.onlineUsers().includes(this.member().id));

  toggleLike(event : Event){
    event.stopPropagation(); //interrompe la propagazione per evitare di essere indirizzati alla pagina dei dettagli dell'utente quando si fa click
    this.likeService.toggleLike(this.member().id).subscribe({
      next: () => {
        if (this.hasLiked()){
          this.likeService.likeIds.update(ids => ids.filter(x => x !== this.member().id))
        }else{
          this.likeService.likeIds.update(ids => [...ids, this.member().id])
        }
      }
    })
  }

}
