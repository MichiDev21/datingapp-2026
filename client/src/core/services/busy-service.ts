import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})

//busyRequestCount è  un  signal che  tiene  traccia delle  richieste  in corso.
// busy()  incrementa il  contatore  quando inizia  un’operazione.
// idle() lo  decrementa  quando finisce,  senza  andare sotto  zero.
// Utile per  mostrare  uno spinner  globale  quando busyRequestCount() > 0.

export class BusyService {
  busyRequestCount = signal(0);

  busy(){
    this.busyRequestCount.update(current => current + 1 );
  }

  idle(){
    this.busyRequestCount.update(current => Math.max(0, current -1));
  }
  
}
