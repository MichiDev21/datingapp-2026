import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AccountService } from '../services/account-service';

export const jwtInterceptor: HttpInterceptorFn = (req, next) => {
  const accountService = inject(AccountService); //accesso al servizio account im modo da ottenere l'accesso all'utente

  const user = accountService.currentUser(); 

  if (user){
    req = req.clone({  //creazione clone della richiesta
      setHeaders: {
        Authorization: `Bearer ${user.token}`
      }
    })
  }


  return next(req);


};
