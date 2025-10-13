import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class SwitchService {

  constructor() { }
  control : number = 0;
  switchInOrUp : boolean = true;
  toggleControl(control: number): void {
    this.control = control;
    localStorage.setItem('control', JSON.stringify(control)); 
  }
  getControl(): number {
    const savedControl = localStorage.getItem('control');
    return savedControl ? JSON.parse(savedControl) : this.control;
  }
  toggleSwitchInOrUp()
  {
    this.switchInOrUp = !this.switchInOrUp;
  }
  getSwitchInOrUp()
  { 
    
    return this.switchInOrUp
  }


}
