import { TestBed } from '@angular/core/testing';
import { CustomerOrinatedReportGenerationService } from './customer-orinated-report-generation-service';

describe('CustomerOrinatedReportGenerationService', () => {
  let service: CustomerOrinatedReportGenerationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CustomerOrinatedReportGenerationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
