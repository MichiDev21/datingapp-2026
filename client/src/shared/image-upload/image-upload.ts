import { Component, input, output, signal } from '@angular/core';

@Component({
  selector: 'app-image-upload',
  imports: [],
  templateUrl: './image-upload.html',
  styleUrl: './image-upload.css',
})

//imageSrc →  anteprima  dell’immagine  (string/base64/ArrayBuffer)
// isDragging →  indica  se  l’utente sta  trascinando  un  file sulla  dropzone
// fileToUpload  →  contiene il  file  selezionato  da caricare

export class ImageUpload {
  protected imageSrc =signal<string | ArrayBuffer | null | undefined>(null);
  protected isDragging = false;
  private fileToUpload: File | null = null;
  uploadFile = output<File>();
  loading = input<boolean>(false);

  onDragOver(event: DragEvent){ //attiva lo  stato  di trascinamento.
    event.preventDefault(); //Impedisce il  comportamento  di default  del  browser (che  altrimenti  aprirebbe il  file).
    event.stopPropagation(); //Evita che  l’evento  si propaghi  ad  altri elementi.
    this.isDragging = true; //Attiva  uno  stato che  puoi  usare per  cambiare  stile (es.  bordo  blu, highlight).
  }

    onDragLeave(event: DragEvent){ // disattiva  lo  stato di  trascinamento.
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false; //il file non è più sopra l'area
  }

    onDrop(event: DragEvent){ //prende  il file  rilasciato  e lo  manda  a previewImage
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;

    if(event.dataTransfer?.files.length){
      const file = event.dataTransfer.files[0]; //contiene  i file  rilasciati
      this.previewImage(file); //L’utente  ha rilasciato  un  file, ora  mostriamo  l’anteprima.”
      this.fileToUpload = file;
    }
  }

  onCancel(){
    this.fileToUpload = null;
    this.imageSrc.set(null);
  }

  onUploadFile(){
    if(this.fileToUpload){
      this.uploadFile.emit(this.fileToUpload)
    }
  }

  private previewImage(file: File){ //usa  FileReader  per convertire  il  file in  base64  e mostrarlo  come  anteprima.
    const reader = new FileReader(); //Crea un  oggetto  JavaScript che  legge  file dal  computer.
    reader.onload = (e) => this.imageSrc.set(e.target?.result); // viene  eseguito quando  la  lettura è  completata.
    reader.readAsDataURL(file); //converte il  file  in una  stringa  base64
  }

}
