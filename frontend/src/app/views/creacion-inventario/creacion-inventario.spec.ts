import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreacionInventario } from './creacion-inventario';

describe('CreacionInventario', () => {
  let component: CreacionInventario;
  let fixture: ComponentFixture<CreacionInventario>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreacionInventario],
    }).compileComponents();

    fixture = TestBed.createComponent(CreacionInventario);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
