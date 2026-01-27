import { Component, inject } from '@angular/core';
import { Nav } from "../layout/nav/nav";
import { Router, RouterOutlet } from '@angular/router';
import { ConfirmDialog } from "../shared/confirm-dialog/confirm-dialog";



@Component({
  selector: 'app-root',
  imports: [Nav, RouterOutlet, ConfirmDialog],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected router = inject(Router)
  /*
  private http = inject(HttpClient);
  protected  title = 'Dating App';
  protected members = signal<User[]>([]) 

   /*
  async ngOnInit(){
  this.setCurrentUser();
   this.members.set(await this.getMembers());
   
  }

  /*
  setCurrentUser(){
        const userString = localStorage.getItem('user');  //const si usa per valori che non cambiano
        if (!userString) return; //se la stringa non c'è si ritorna al metodo
        const user = JSON.parse(userString); //convertiamo la stringa in JSON
        this.accountService.currentUser.set(user); //utilizziamo l'utente corrente e gli passiamo l'oggetto
                                                
      }
        */
  

 
  /*    async getMembers(){
    try {
      return lastValueFrom(this.http.get<User[]>('http://localhost:5036/api/members'))
    } catch (error) {
      console.log(error);
      throw error;
      
    }
    
  }
*/
 
}
