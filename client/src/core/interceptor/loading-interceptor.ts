import { HttpEvent, HttpInterceptorFn, HttpParams } from '@angular/common/http';
import { inject } from '@angular/core';
import { BusyService } from '../services/busy-service';
import { delay, finalize, of, tap } from 'rxjs';

const cache = new Map<string, HttpEvent<unknown>>(); //

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const busyService = inject(BusyService);

  const generateCachekey =(url: string, params : HttpParams): string => {
    const paramString = params.keys().map(key => `${key}=${params.get(key)}`).join('&');
    return paramString ? `${url}?${paramString}` : url;
  }

  //usiamo questo metodo per invalidare la cache in base al tipo di richiesta in arrivo e all'URL 
  const invalidateCache = (urlPatter : string) => {
    for (const key of cache.keys()){
      if (key.includes(urlPatter)){
        cache.delete(key);
        console.log(`Cache invalidated for: ${key}`);
      }
    }
  }

  const cacheKey = generateCachekey(req.url, req.params);

  if(req.method.includes('POST') && req.url.includes('/likes')){
    invalidateCache('/likes')
  }

  if(req.method.includes('POST') && req.url.includes('/messages')){
    invalidateCache('/messages')
  }

  if (req.method.includes('POST') && req.url.includes('/logout')){
    cache.clear();
  }


  //Controlla  se  la  richiesta  è  GET 
  // Cerca  una  risposta  già  salvata  nella  cache  usando  la  URL  come  chiave
  // Se  la  trova,  restituisce  subito  la  risposta  senza  chiamare  il  server
  
  if(req.method === 'GET'){
    const cachedResponse = cache.get(cacheKey);
    if(cachedResponse){
      return of (cachedResponse);
    }
  }

  busyService.busy();

  return next(req).pipe(
    delay(500),
    tap(response =>{
      cache.set(cacheKey, response)
    }),
    finalize (() =>{
      busyService.idle()
    })
  )
};
