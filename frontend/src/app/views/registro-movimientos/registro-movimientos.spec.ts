import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RegistroMovimientos } from './registro-movimientos';

describe('RegistroMovimientos', () => {
  let component: RegistroMovimientos;
  let fixture: ComponentFixture<RegistroMovimientos>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegistroMovimientos],
    }).compileComponents();

    fixture = TestBed.createComponent(RegistroMovimientos);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
