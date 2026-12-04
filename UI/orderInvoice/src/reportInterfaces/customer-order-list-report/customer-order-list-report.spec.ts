import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CustomerOrderListReport } from './customer-order-list-report';

describe('CustomerOrderListReport', () => {
  let component: CustomerOrderListReport;
  let fixture: ComponentFixture<CustomerOrderListReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerOrderListReport],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerOrderListReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
