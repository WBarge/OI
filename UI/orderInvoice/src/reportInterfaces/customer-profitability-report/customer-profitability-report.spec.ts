import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CustomerProfitabilityReport } from './customer-profitability-report';

describe('CustomerProfitabilityReport', () => {
  let component: CustomerProfitabilityReport;
  let fixture: ComponentFixture<CustomerProfitabilityReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerProfitabilityReport],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerProfitabilityReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
