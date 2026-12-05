import { inject, Service } from '@angular/core';
import { ErrorHandlerService, HandleError } from '../../utils/error-handler.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config-service';
import { catchError, map, Observable } from 'rxjs';
import { ListRequest } from '../../model/requests/list-request';
import { FilterDetail, FilterDictionary } from '../../model/requests/filter-detail';
import { ReportListResult } from '../../model/results/reporting/reportListResult';
import { ReportSearch } from '../../model/results/reporting/reportSearch';


@Service()
export class ReportsGenerated {
  private http=inject(HttpClient);
  private configService = inject(ConfigService);
  private httpErrorHandler=inject( ErrorHandlerService);

  private handleError: HandleError;

  constructor() {
    this.handleError = this.httpErrorHandler.createHandleError('ReportGenerationService');
  }

  getReports(currentPage: number =1 ,
    pageSize: number = 10 ,
    filters?:FilterDictionary ):Observable<ReportListResult>{

      var filtersAsObject:any = null;
      if(filters && filters?.size>0){
        filtersAsObject = {};
        filters?.forEach((value:FilterDetail[],key:string)=>{
          var tempObj = {[key]:value};
          filtersAsObject = Object.assign(filtersAsObject,tempObj);
        });
      }

      var reportUrl = this.configService.config.reportingApiUrl + 'Report/';

      var request:ListRequest = {
        page: currentPage,
        pageSize: pageSize,
        filters:  filtersAsObject
      };
      return this.http.post<ReportListResult>(reportUrl,request)
        .pipe(
          map((results:any) => {
            const returnValue = new ReportListResult();
            returnValue.totalRecordSize = results.totalRecordSize;
            returnValue.data = results.data.map((report:any) => {
              const tempReport = new ReportSearch();
              tempReport.idValue = report.id;
              tempReport.name = report.name;
              tempReport.createdBy = report.createdBy;
              tempReport.created = new Date(report.created);
              tempReport.isReport = report.isReport;
              return tempReport;
            });
            return returnValue;
          }),
          catchError(this.handleError<ReportListResult>('getReports'))
        );
  }

}
