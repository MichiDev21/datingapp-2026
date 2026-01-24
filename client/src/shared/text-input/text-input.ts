import { Component, input, Self } from '@angular/core';
import { ControlValueAccessor, FormControl, NgControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-text-input',
  imports: [ReactiveFormsModule],
  templateUrl: './text-input.html',
  styleUrl: './text-input.css',
})

//Il ControlValueAccessor è un'Interfaccia  che  permette ad  Angular  di  usare un  componente  custom
// come se  fosse  un  normale form  control  (input,  select, ecc.).
export class TextInput implements ControlValueAccessor {
  label = input<string>('');
  type = input<string>('text');
  maxDate = input<string> ('');
  

  constructor(@Self() public ngControl : NgControl){  //@Self()  = “prendi  la  dipendenza solo  da  qui, non  andare  in su  nella  gerarchia”.
    this.ngControl.valueAccessor = this;
  }

  writeValue(obj: any): void {
  }

  registerOnChange(fn: any): void {
  }

  registerOnTouched(fn: any): void {
  }

 get control(): FormControl{
  return this.ngControl.control as FormControl
 }

}
