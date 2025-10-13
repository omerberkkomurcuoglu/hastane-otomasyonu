import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RadiologicalComponent } from './radiological.component';

describe('RadiologicalComponent', () => {
  let component: RadiologicalComponent;
  let fixture: ComponentFixture<RadiologicalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RadiologicalComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RadiologicalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
