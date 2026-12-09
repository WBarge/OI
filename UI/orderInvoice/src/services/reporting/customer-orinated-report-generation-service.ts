import { Service,inject } from '@angular/core';
import { ErrorHandlerService, HandleError } from '../../utils/error-handler.service';
import { HttpClient } from '@angular/common/http';
import { ConfigService } from '../config/config-service';
import { catchError, map, Observable } from 'rxjs';
import { OrderStatus } from '../../model/results/order/orderStatus';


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

  public generateCustomerOrderListReport(startDate: Date|null, endDate: Date|null,customerId: string|null,orderStatus: OrderStatus|null):Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'CustomerOrderList';
    var requestBody = {
      startDate: startDate ? startDate.toISOString() : null,
      endDate: endDate ? endDate.toISOString() : null,
      customerId: customerId,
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

  public generateCustomerProfitabilityReport(startDate: Date|null, endDate: Date|null,customerId: string|null,orderStatus: OrderStatus|null):Observable<string>{
    var reportUrl = this.configService.config.reportingApiUrl + 'CustomerProfitability';
    var requestBody = {
      startDate: startDate ? startDate.toISOString() : null,
      endDate: endDate ? endDate.toISOString() : null,
      customerId: customerId,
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

}
