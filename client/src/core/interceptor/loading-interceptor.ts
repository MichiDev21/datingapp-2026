import { HttpEvent, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { BusyService } from '../services/busy-service';
import { delay, finalize, of, tap } from 'rxjs';

const cache = new Map<string, HttpEvent<unknown>>(); //

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const busyService = inject(BusyService);


  //Controlla  se  la  richiesta  è  GET 
  // Cerca  una  risposta  già  salvata  nella  cache  usando  la  URL  come  chiave
  // Se  la  trova,  restituisce  subito  la  risposta  senza  chiamare  il  server
  
  if(req.method === 'GET'){
    const cachedResponse = cache.get(req.url);
    if(cachedResponse){
      return of (cachedResponse);
    }
  }

  busyService.busy();

  return next(req).pipe(
    delay(500),
    tap(response =>{
      cache.set(req.url, response)
    }),
    finalize (() =>{
      busyService.idle()
    })
  )
};
