import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UserOrderBreakDownReport } from './user-order-break-down-report';

describe('UserOrderBreakDownReport', () => {
  let component: UserOrderBreakDownReport;
  let fixture: ComponentFixture<UserOrderBreakDownReport>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserOrderBreakDownReport],
    }).compileComponents();

    fixture = TestBed.createComponent(UserOrderBreakDownReport);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
