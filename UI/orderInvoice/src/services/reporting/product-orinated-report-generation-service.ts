import { Service,inject } from '@angular/core';
import { ErrorHandlerService, HandleError } from '../../utils/error-handler.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config-service';
import { catchError, map, Observable } from 'rxjs';


@Service()
export class ProductOrinatedReportGenerationService {
  private http=inject(HttpClient);
  private configService = inject(ConfigService);
  private httpErrorHandler=inject( ErrorHandlerService);

  private handleError: HandleError;

  constructor() {
    this.handleError = this.httpErrorHandler.createHandleError('ReportGenerationService');
  }

  public generateProductListReport():Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'ProductList';

    return this.http.post(reportUrl,null,{ headers: { 'Content-Type': 'application/json' } })
      .pipe(
        map((results:any) => {
          return results as string;
        }),
        catchError(this.handleError<string>('generateCustomerListReport'))
      );
  }
}
