import { Service,inject } from '@angular/core';
import { ErrorHandlerService, HandleError } from '../../utils/error-handler.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config-service';
import { catchError, map, Observable } from 'rxjs';
import { OrderStatus } from '../../model/results/order/orderStatus';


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

  public generateProductProfitabilityReport(startDate: Date|null, endDate: Date|null,orderStatus: OrderStatus|null):Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'ProductProfitability';
    var requestBody = {
      startDate: startDate ? startDate.toISOString() : null,
      endDate: endDate ? endDate.toISOString() : null,
      orderStatus: orderStatus
    };

    return this.http.post(reportUrl, requestBody, { headers: { 'Content-Type': 'application/json' } })
      .pipe(
        map((results:any) => {
          return results as string;
        }),
        catchError(this.handleError<string>('generateCustomerOrderListReport'))
      );
  }

  public generateProductPriceInconsistencyReport():Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'ProductPriceInconsistency';

    return this.http.post(reportUrl, null, { headers: { 'Content-Type': 'application/json' } })
      .pipe(
        map((results:any) => {
          return results as string;
        }),
        catchError(this.handleError<string>('generateCustomerOrderListReport'))
      );
}//

}
