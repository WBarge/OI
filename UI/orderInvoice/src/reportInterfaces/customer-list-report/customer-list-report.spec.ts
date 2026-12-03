import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CustomerListReport } from './customer-list-report';

describe('CustomerListReport', () => {
  let component: CustomerListReport;
  let fixture: ComponentFixture<CustomerListReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerListReport],
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerListReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
