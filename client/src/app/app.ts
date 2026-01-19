import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, Signal, signal } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { Nav } from "../layout/nav/nav";
import { AccountService } from '../core/services/account-service';
import { Home } from "../features/home/home";
import { User } from '../types/user';


@Component({
  selector: 'app-root',
  imports: [Nav, Home],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit{
  private accountService = inject (AccountService);
  private http = inject(HttpClient);
  protected  title = 'Dating App';
  protected members = signal<User[]>([]) 

  async ngOnInit(){
   this.setCurrentUser();
   this.members.set(await this.getMembers());
   
  }

  setCurrentUser(){
        const userString = localStorage.getItem('user');  //const si usa per valori che non cambiano
        if (!userString) return; //se la stringa non c'è si ritorna al metodo
        const user = JSON.parse(userString); //convertiamo la stringa in JSON
        this.accountService.currentUser.set(user); //utilizziamo l'utente corrente e gli passiamo l'oggetto
                                                
      }
  

  async getMembers(){
    try {
      return lastValueFrom(this.http.get<User[]>('http://localhost:5036/api/members'))
    } catch (error) {
      console.log(error);
      throw error;
      
    }
    
  }

 
}
