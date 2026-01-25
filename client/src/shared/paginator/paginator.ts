import { Component, computed, input, model, output } from '@angular/core';

@Component({
  selector: 'app-paginator',
  imports: [],
  templateUrl: './paginator.html',
  styleUrl: './paginator.css',
})
export class Paginator {
  pageNumber = model(1); 
  pageSize = model(10);
  totalCount= input(0);
  totalPages = input(0);
  pageSizeOptions = input([5, 10, 20 ,50])

  pageChange =output<{pageNumber: number, pageSize : number}>();

  lastItemIndex = computed(() =>{
    return Math.min(this.pageNumber() * this.pageSize(), this.totalCount())
  })

  onPageChange(newPage?: number, pageSize? : EventTarget | null){
    if (newPage) this.pageNumber.set(newPage);
    if (pageSize) {
      const size = Number((pageSize as HTMLSelectElement).value)
      this.pageSize.set(size);
    }

    this.pageChange.emit({
      pageNumber: this.pageNumber(),
      pageSize: this.pageSize()
    })
  }
}

// Questo  codice  implementa la  logica  completa di  un  paginatore:
//  mantiene  lo  stato della  pagina  corrente e  della  dimensione della  pagina, 
// reagisce ai  cambiamenti  dell’utente e  comunica  al componente  padre  quando la  paginazione 
//  deve essere  aggiornata.
// In  pratica:
// gestisce  internamente numero  di  pagina e  page  size in  modo  reattivo (con  Signals)
// riceve dal  padre  il totale  degli  elementi e  le  opzioni di  page  size
// calcola  quale  sia l’ultimo  elemento  visualizzato nella  pagina  corrente
// aggiorna  lo  stato quando  l’utente  cambia pagina  o  seleziona una  nuova  page size
// notifica  il componente  padre  emettendo un  evento  con i  nuovi  valori di  paginazione
// È quindi  un  componente che  centralizza  tutta la  logica  di paginazione,  
// mantenendo  sincronizzati stato  interno  e comunicazione  verso  l’esterno.









//Model signal  =  WritableSignal  con supporto  integrato  al  two‑way binding.
// Sostituisce  @Input()  +  @Output() per  comunicazione  padre‑figlio.
// Si  usa con  model()  nel  componente figlio
// Nel  padre  si  usa con  la  sintassi  [(prop)]="value".
