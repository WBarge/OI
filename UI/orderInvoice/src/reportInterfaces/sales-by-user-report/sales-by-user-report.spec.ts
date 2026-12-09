import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SalesByUserReport } from './sales-by-user-report';

describe('SalesByUserReport', () => {
  let component: SalesByUserReport;
  let fixture: ComponentFixture<SalesByUserReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesByUserReport],
    }).compileComponents();

    fixture = TestBed.createComponent(SalesByUserReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
