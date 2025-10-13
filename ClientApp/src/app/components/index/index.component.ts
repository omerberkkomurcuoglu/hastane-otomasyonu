import { Component } from '@angular/core';
import { trigger, state, style, transition, animate } from '@angular/animations';
import { SwitchService } from 'src/app/services/switch.service';

@Component({
  selector: 'app-index',
  templateUrl: './index.component.html',
  styleUrls: ['./index.component.css'],
  animations: [
    trigger('slideInLeft', [
      state('void', style({ opacity: 0, transform: 'translateX(-100%)' })), // Sol kayma
      state('*', style({ opacity: 1, transform: 'translateX(0)' })), // Normal durum
      transition(':enter', [animate('500ms linear')]), // Giriş animasyonu
      transition(':leave', [animate('500ms linear')]) // Çıkış animasyonu
    ]),
    trigger('slideInRight', [
      state('void', style({ opacity: 0, transform: 'translateX(100%)' })), // Sağ kayma
      state('*', style({ opacity: 1, transform: 'translateX(0)' })), // Normal durum
      transition(':enter', [animate('500ms linear')]), // Giriş animasyonu
      transition(':leave', [animate('500ms linear')]) // Çıkış animasyonu
    ])
  ]
})
export class IndexComponent {
  
  control : number;
  constructor(private switchservice:SwitchService)
  {
    localStorage.clear();
    this.control = switchservice.getControl()
  } 
  toggleControl(c : number)
  {
    this.switchservice.toggleControl(c);
    this.control = this.switchservice.getControl()
  }
}
