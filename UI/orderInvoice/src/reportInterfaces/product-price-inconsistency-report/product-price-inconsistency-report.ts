import { ChangeDetectorRef, Component, inject } from '@angular/core';

import { ProductOrinatedReportGenerationService } from '../../services/reporting/product-orinated-report-generation-service';
import { ReportStatusService } from '../../services/reporting/report-status-service';
import { NotificationService } from '../../utils/notification-service';
import { ReportDownloadService } from '../../services/reporting/report-download-service';

import { FieldsetModule } from 'primeng/fieldset';
import { ButtonModule } from 'primeng/button';


@Component({
  imports: [FieldsetModule,
    ButtonModule],
  selector: 'app-product-price-inconsistency-report',
  styleUrl: './product-price-inconsistency-report.css',
  templateUrl: './product-price-inconsistency-report.html',
})
export class ProductPriceInconsistencyReport {
   private reportGenerationService = inject(ProductOrinatedReportGenerationService);
  private reportDownloadService = inject(ReportDownloadService);
  private reportStatus = inject(ReportStatusService);
  private changeDetector = inject(ChangeDetectorRef);
  private notify=inject(NotificationService);
  private reportId:string|null = null;

    public generateReport(event:any) {
    this.reportGenerationService.generateProductPriceInconsistencyReport().subscribe((reportId:string)=>{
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
    this.reportDownloadService.downloadReport(this.reportId,"ProductPriceInconsistency.pdf").subscribe((result:boolean)=>{
      if (result){
        this.notify.success("Report Download","The report has been downloaded successfully");
      }
    });
  }

}

