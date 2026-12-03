import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReportResults } from './report-results';

describe('ReportResults', () => {
  let component: ReportResults;
  let fixture: ComponentFixture<ReportResults>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReportResults],
    }).compileComponents();

    fixture = TestBed.createComponent(ReportResults);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
