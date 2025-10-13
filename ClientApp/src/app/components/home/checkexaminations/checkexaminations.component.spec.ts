import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckexaminationsComponent } from './checkexaminations.component';

describe('CheckexaminationsComponent', () => {
  let component: CheckexaminationsComponent;
  let fixture: ComponentFixture<CheckexaminationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CheckexaminationsComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CheckexaminationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
