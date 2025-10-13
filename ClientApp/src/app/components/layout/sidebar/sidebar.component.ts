import { Component } from '@angular/core';
import { Personal } from 'src/app/models/personal';
import { PersonalService } from 'src/app/services/personal.service';
import { SwitchService } from 'src/app/services/switch.service';


@Component({
  selector: 'app-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css']
})
export class SidebarComponent {
   control:number;
   personal : Personal | null=null;
  constructor(private switchservice:SwitchService,private personalservice:PersonalService)
  {
    this.control = switchservice.getControl()
  }
  ngOnInit(): void {
    this.personal = this.personalservice.personal;   
  }
  
  
}
