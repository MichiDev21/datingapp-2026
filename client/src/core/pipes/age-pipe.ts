import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'age',
})
export class AgePipe implements PipeTransform {

  transform(value: string): number {  //ritorna l'età del membro
   const today = new Date(); //creiamo l'età in base alla data di nascita dell'utente
   const dob = new Date(value);  //dob = date of birth

   let age = today.getFullYear() - dob.getFullYear();  //per ottenere la loro età sottriamo il dob dall'anno intero
   const monthDiff = today.getMonth() - dob.getMonth(); //data del mese di oggi meno la data del mese del dob

   if(monthDiff < 0 || (monthDiff === 0 && today.getDate()< dob.getDate())) {
    age--;

   } //La  condizione  controlla  se il  compleanno  deve  ancora arrivare  quest’anno ,Se  sì,  l’età  calcolata viene  ridotta  di  1.

   return age;

  }

}
