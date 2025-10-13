import { Component, EventEmitter, Output ,Input} from '@angular/core';
@Component({
  selector: 'app-banner-cover',
  templateUrl: './banner-cover.component.html',
  styleUrls: ['./banner-cover.component.css']
})
export class BannerCoverComponent {
  @Output() sectionClicked = new EventEmitter<void>();
   @Input() section!: number; 
  onClick() {
    this.sectionClicked.emit();
  }
}
