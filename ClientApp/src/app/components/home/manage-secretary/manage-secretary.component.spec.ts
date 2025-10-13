import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManageSecretaryComponent } from './manage-secretary.component';

describe('ManageSecretaryComponent', () => {
  let component: ManageSecretaryComponent;
  let fixture: ComponentFixture<ManageSecretaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ManageSecretaryComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ManageSecretaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
