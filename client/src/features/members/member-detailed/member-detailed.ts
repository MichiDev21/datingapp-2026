import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { Member } from '../../../types/member';
import { AgePipe } from '../../../core/pipes/age-pipe';

@Component({
  selector: 'app-member-detailed',
  imports: [RouterLink, RouterLinkActive, RouterOutlet, AgePipe],
  templateUrl: './member-detailed.html',
  styleUrl: './member-detailed.css',
})
export class MemberDetailed implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  protected member = signal<Member | undefined>(undefined);
  protected title= signal<string | undefined>('Profile');

  ngOnInit(): void {
    this.route.data.subscribe({
      next : data => this.member.set(data['member']) //ci da accesso all'oggetto membro
    })
    this.title.set(this.route.firstChild?.snapshot?.title); //Imposta e aggiorna il titolo della pagina

    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd) // lascia  passare  solo gli  eventi  di tipo  NavigationEnd,  cioè quando  la  navigazione è  completata.
    ).subscribe({
      next : () => {
        this.title.set(this.route.firstChild?.snapshot?.title) //aggiorna il titolo ogni volta che l’utente naviga dentro il componente.
      }
    })
  }

}
