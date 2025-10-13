import { Component } from '@angular/core';
import { SwitchService } from 'src/app/services/switch.service';
import { trigger, state, style, transition, animate } from '@angular/animations';
@Component({
  selector: 'app-authentication',
  templateUrl: './authentication.component.html',
  styleUrls: ['./authentication.component.css'],
  animations: [
    trigger('slideIn', [
      transition(':enter', [
        style({ transform: 'translateY(100%)', opacity: 0 }), // Alt pozisyona ayarlama
        animate('300ms ease-out', style({ transform: 'translateY(0)', opacity: 1 })) // Yukarı doğru kayma
      ]),
      transition(':leave', [
        animate('300ms ease-out', style({ transform: 'translateY(-100%)', opacity: 0 })) // Yukarı kayma
      ])
    ])
  ]
  
})
export class AuthenticationComponent {
  
  constructor(private switchservice:SwitchService)
  {
    
  } 
  getSwitchInOrUp()
  {
    return this.switchservice.getSwitchInOrUp();

  }

}
