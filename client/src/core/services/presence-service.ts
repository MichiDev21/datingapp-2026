import { inject, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import { ToastService } from './toast-service';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { User } from '../../types/user';
import { Message } from '../../types/message';

@Injectable({
  providedIn: 'root',
})
export class PresenceService {
  private hubUrl  =environment.hubUrl;
  private toast = inject(ToastService);
  hunConnection?: HubConnection;
  onlineUsers = signal<string[]>([]);

  createHubConnection (user : User){
    this.hunConnection = new HubConnectionBuilder()
      .withUrl(this.hubUrl + 'presence', {
        accessTokenFactory: () => user.token
      })
      .withAutomaticReconnect()
      .build();

    this.hunConnection.start()
      .catch(error => console.log(error));

    this.hunConnection.on('UserOnline', userId => {
      this.onlineUsers.update(users => [...users, userId])
    })

    this.hunConnection.on('UserOffline', userId => {
      this.onlineUsers.update(users => users.filter(x => x !== userId))
    });

    this.hunConnection.on('GetOnlineUsers', userIds => {
      this.onlineUsers.set(userIds);
    });

    this.hunConnection.on('NewMessageReceived', (message : Message) =>{
      this.toast.info(message.senderDisplayName + ' has sent you a new message', 
        10000, message.senderImageUrl, `/members/${message.senderId}/messages`);
    })
  }

  stopHubConnection(){
    if (this.hunConnection?.state === HubConnectionState.Connected){
      this.hunConnection.stop().catch(error => console.log(error))
    }
  }
}
