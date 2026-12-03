import { TestBed } from '@angular/core/testing';
import { ProductOrinatedReportGenerationService } from './product-orinated-report-generation-service';

describe('ProductOrinatedReportGenerationService', () => {
  let service: ProductOrinatedReportGenerationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ProductOrinatedReportGenerationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
