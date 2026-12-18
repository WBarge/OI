import { Component,inject,ChangeDetectionStrategy } from '@angular/core';
import { Router } from '@angular/router';
import {  DatePipe } from '@angular/common';

import { FormsModule } from '@angular/forms';

import { FilterMetadata } from 'primeng/api';
import { TableLazyLoadEvent, TableModule, TablePageEvent,TableRowSelectEvent } from 'primeng/table';
import { FieldsetModule } from 'primeng/fieldset';
import { ToolbarModule } from 'primeng/toolbar';
import { IftaLabelModule } from 'primeng/iftalabel';
import { InputTextModule} from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { ButtonModule } from 'primeng/button';
import { Download } from '@primeicons/angular/download';

import { NotificationService } from '../../utils/notification-service';
import { FilterTransformerService } from '../../services/transformers/filter-transformer.service';
import { ReportsGenerated } from '../../services/reporting/reports-generated';
import { ReportDownloadService } from '../../services/reporting/report-download-service';


import { ReportListResult } from '../../model/results/reporting/reportListResult';
import { ReportSearch } from '../../model/results/reporting/reportSearch';
import {OrderStatus, orderStatusToString} from '../../model/results/order/orderStatus';

import { LayoutService } from '../../services/layout/layout-service';
@Component({
  imports: [TableModule,
        DatePipe,
        FieldsetModule,
        ToolbarModule,
        IftaLabelModule,
        InputTextModule,
        ButtonModule,
        Download,
        FormsModule,
        InputNumberModule],
  providers: [FilterTransformerService,ReportsGenerated,ReportDownloadService],
  changeDetection: ChangeDetectionStrategy.Eager,
  selector: 'app-report-results',
  styleUrl: './report-results.css',
  templateUrl: './report-results.html',
})
export class ReportResults {
  private notify=inject(NotificationService);
  /** phone or not: on a phone each row/field is arranged for a narrow screen (see the template) */
  public readonly layout = inject(LayoutService);
  private router = inject(Router);

  reports!:ReportSearch[];
  currentPage:number =1;
  pageSize:number = 10;
  totalItems:number = 0;
  filters?: {
    [s: string]: FilterMetadata | FilterMetadata[] | undefined;
  };

  private dataService=inject(ReportsGenerated);
  private filterTransformer=inject(FilterTransformerService);
private reportDownloadService = inject(ReportDownloadService);

  constructor()  {
  }

  formatOrderStatus(status: OrderStatus):string {
    return orderStatusToString(status);
  }

  loadReports(){
    this.notify.info('System Message','Loading Reports',100);
      var transFormedFilters = this.filterTransformer?.transformGridFilters(this.filters);
    this.dataService.getReports(this.currentPage,this.pageSize,transFormedFilters)
      .subscribe((results:ReportListResult)=>{
        this.reports = results.data;
        this.totalItems = results.totalRecordSize
      });
  }

  loadReportsLazy(event: TableLazyLoadEvent) {
    this.filters = event.filters;
    this.loadReports();
  }

  pageChange(event:TablePageEvent){
    this.pageSize = event.rows;
    this.currentPage = event.first/this.pageSize + 1;
  }

  onSelect(event:TableRowSelectEvent){
      var id = event.data.idValue;
      this.router.navigate(["/orderInvoice",id]);
  }

  public downloadReport(report:ReportSearch){
    this.notify.info('System Message','Downloading Report',100);
    var fileName = report.name + ".pdf";
    this.reportDownloadService.downloadReport(report.idValue,fileName)
      .subscribe((result:boolean)=>{
      if (result){
        this.notify.success("Invoice Download","The invoice has been downloaded successfully");
      }
    });
  }

  public done(event: any) {
    this.router.navigate(["/home"]);
  }
}
