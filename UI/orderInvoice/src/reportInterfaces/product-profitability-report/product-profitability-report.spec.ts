import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductProfitabilityReport } from './product-profitability-report';

describe('ProductProfitabilityReport', () => {
  let component: ProductProfitabilityReport;
  let fixture: ComponentFixture<ProductProfitabilityReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductProfitabilityReport],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductProfitabilityReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
