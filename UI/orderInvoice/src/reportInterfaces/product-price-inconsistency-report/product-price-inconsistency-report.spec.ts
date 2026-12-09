import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductPriceInconsistencyReport } from './product-price-inconsistency-report';

describe('ProductPriceInconsistencyReport', () => {
  let component: ProductPriceInconsistencyReport;
  let fixture: ComponentFixture<ProductPriceInconsistencyReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductPriceInconsistencyReport],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductPriceInconsistencyReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
