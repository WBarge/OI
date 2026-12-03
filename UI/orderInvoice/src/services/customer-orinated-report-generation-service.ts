import { Service,inject } from '@angular/core';
import { ErrorHandlerService, HandleError } from '../utils/error-handler.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from './config-service';
import { catchError, map, Observable } from 'rxjs';


@Service()
export class CustomerOrinatedReportGenerationService {
  private http=inject(HttpClient);
  private configService = inject(ConfigService);
  private httpErrorHandler=inject( ErrorHandlerService);

  private handleError: HandleError;

  constructor() {
    this.handleError = this.httpErrorHandler.createHandleError('ReportGenerationService');
  }

  public generateCustomerListReport():Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'CustomerList';

    return this.http.post(reportUrl,null,{ headers: { 'Content-Type': 'application/json' } })
      .pipe(
        map((results:any) => {
          return results as string;
        }),
        catchError(this.handleError<string>('generateCustomerListReport'))
      );
  }
}
