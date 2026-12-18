import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { UserOrinatedReportGenerationService } from '../../services/reporting/user-orinated-report-generation-service';
import { ReportDownloadService } from '../../services/reporting/report-download-service';
import { ReportStatusService } from '../../services/reporting/report-status-service';
import { NotificationService } from '../../utils/notification-service';

import { FieldsetModule } from 'primeng/fieldset';
import { ButtonModule } from 'primeng/button';
import { DatePickerModule } from 'primeng/datepicker';
import { SelectModule } from 'primeng/select';
import { DialogModule } from 'primeng/dialog';

import { OrderStatus } from '../../model/results/order/orderStatus';

import { LayoutService } from '../../services/layout/layout-service';
@Component({
  imports: [
    FormsModule,
    FieldsetModule,
    ButtonModule,
    DatePickerModule,
    SelectModule,
    DialogModule],
  selector: 'app-user-order-break-down-report',
  styleUrl: './user-order-break-down-report.css',
  templateUrl: './user-order-break-down-report.html',
})
export class UserOrderBreakDownReport {
  private reportGenerationService = inject(UserOrinatedReportGenerationService);
    private reportDownloadService = inject(ReportDownloadService);
    private reportStatus = inject(ReportStatusService);
  /** phone or not: a phone gets the full screen date picker and full width fields */
  public readonly layout = inject(LayoutService);
    private changeDetector = inject(ChangeDetectorRef);
    private notify=inject(NotificationService);
    private reportId:string|null = null;

    dates: Date[] | undefined;
    selectedOrderStatus: OrderStatus = OrderStatus.None;
    orderStatuses: { label: string; value: OrderStatus }[] = Object.entries(OrderStatus)
    .filter(([, value]) => typeof value === 'number')
    .map(([label, value]) => ({ label, value: value as OrderStatus }));
    showCustomerDialog: boolean = false;

    public generateReport(event:any) {
      const startDate: Date|null = this.dates ? this.dates[0] : null;
      const endDate: Date|null = this.dates ? this.dates[1] : null;
      this.reportGenerationService.generateUserOrderBreakDownReport(startDate, endDate,  this.selectedOrderStatus).subscribe((reportId:string)=>{
        if (typeof reportId !== 'string' || !reportId) {
          return;   // the request failed and the error handler has already told the user
        }
        this.reportId = reportId;
        this.reportStatus.markPending(reportId);
        this.changeDetector.markForCheck();   // the id is a plain field, so tell the view it changed
        const TOAST_LIFE_MS:number = 1000;
        this.notify.success("Report Creation","The report creation has been started successfully. You will be notified when the report is ready to download",TOAST_LIFE_MS);
      });
    }

    public get canDownloadReport():boolean{
      const status = this.reportStatus.status(this.reportId);
      if (status === 'ready') {
        return true;
      }
      return false;
    }

    public downloadReport() {
      if (this.reportId === null) {
        this.notify.error("ERROR","The report must be created before it can be downloaded");
        return;
      }
      this.reportDownloadService.downloadReport(this.reportId,"UserOrderBreakDown.pdf").subscribe((result:boolean)=>{
        if (result){
          this.notify.success("Report Download","The report has been downloaded successfully");
        }
      });
    }

  }
