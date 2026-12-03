import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductListReport } from './product-list-report';

describe('ProductListReport', () => {
  let component: ProductListReport;
  let fixture: ComponentFixture<ProductListReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductListReport],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductListReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
