import { TestBed } from '@angular/core/testing';
import { ReportsGenerated } from './reports-generated';

describe('ReportsGenerated', () => {
  let service: ReportsGenerated;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ReportsGenerated);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
