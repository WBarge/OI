import { TestBed } from '@angular/core/testing';
import { UserOrinatedReportGenerationService } from './user-orinated-report-generation-service';

describe('UserOrinatedReportGenerationService', () => {
  let service: UserOrinatedReportGenerationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(UserOrinatedReportGenerationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
