import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, EMPTY, map, Observable } from 'rxjs';

import { ConfigService } from '../config/config-service';
import { ErrorHandlerService, HandleError } from '../../utils/error-handler.service';


import { FilterDetail, FilterDictionary } from '../../model/requests/filter-detail';
import { OrderListResult } from '../../model/results/order/order-list-result';
import { ListRequest } from '../../model/requests/list-request';
import { OrderSearch } from '../../model/results/order/order-search';
import { Order } from '../../model/results/order/order';
import { ProductOrdered } from '../../model/results/order/product-ordered';
import { ProductOption } from '../../model/results/product/ProductOption';
import { ProductCharacteristic } from '../../model/results/product/product-characteristic';


@Service()
export class OrdersService {
  private http=inject(HttpClient);
  private configService = inject(ConfigService);
  private httpErrorHandler=inject( ErrorHandlerService);

  private ordersServiceLocation:string = "";
  private orderServiceLocation:string = "";
  private handleError: HandleError;

  constructor(){
    this.orderServiceLocation = this.configService.config.oiApiUrl+"Order";
    this.ordersServiceLocation = this.configService.config.oiApiUrl+"Orders";
    this.handleError = this.httpErrorHandler.createHandleError('OrderService');
  }


  public getOrderById(idValue:string):Observable<Order> {
    var requestUrl = this.orderServiceLocation+'/'+idValue;
        return this.http.get<Order>(requestUrl)
        .pipe(
          map((order:any)=>{
            const tempOrder = new Order();
            tempOrder.idValue = order.id;
            tempOrder.orderNumber= order.orderNumber;
            tempOrder.orderDate = new Date(order.orderDate);
            tempOrder.completedDate =  order.completedDate !==null ? new Date(order.completedDate) :null;
            tempOrder.canceledDate = order.canceledDate !==null ? new Date(order.canceledDate) : null;
            tempOrder.canceledBy = order.canceledBy;
            tempOrder.poNumber = order.poNumber ?? "";
            tempOrder.terms = order.terms ?? "";
            tempOrder.via = order.via ?? "";
            tempOrder.customerId = order.customerId;
            tempOrder.customerName = order.customer  ? `${order.customer.firstName} ${order.customer.lastName}`  : '';
            tempOrder.phoneNumber = order.customer  ? `${order.customer.phoneNumber}`  : '';
            tempOrder.customerEmail = order.customer ? `${order.customer.email}`  : '';
            tempOrder.billingAddress1 = order.billingAddress1;
            tempOrder.billingAddress2 = order.billingAddress2;
            tempOrder.billingCity = order.billingCity;
            tempOrder.billingStateCode = order.billingStateCode;
            tempOrder.billingZipCode = order.billingZipCode;
            tempOrder.shippingAddress1 = order.shippingAddress1;
            tempOrder.shippingAddress2 = order.shippingAddress2;
            tempOrder.shippingCity = order.shippingCity;
            tempOrder.shippingStateCode = order.shippingStateCode;
            tempOrder.shippingZipCode = order.shippingZipCode;
            tempOrder.notes = order.notes;
            tempOrder.orderItems = order.orderItems.map((item:any)=>{
              const tempItem = new ProductOrdered();
              tempItem.idValue = item.id;
              tempItem.name = item.name;
              tempItem.description = item.description;
              tempItem.sku = item.sku;
              tempItem.price = item.price;
              tempItem.cost = item.cost;
              tempItem.quantity = item.quantity;
              tempItem.total = item.total;
              tempItem.productId = item.productId;
              tempItem.options = item.options.map((option:any)=>{
                const tempOption = new ProductOption();
                tempOption.idValue = option.id;
                tempOption.productOptionId = option.productOptionId;
                tempOption.name = option.name;
                tempOption.price = option.price;
                tempOption.productId = option.productId;
                tempOption.productOptionId = option.productOptionId;
                return tempOption;
              });
              tempItem.characteristics = item.characteristics.map((charact:any)=>{
                const tempChar = new ProductCharacteristic();
                tempChar.idValue = charact.id;
                tempChar.productCharacteristicId = charact.productCharacteristicId;
                tempChar.productId = charact.productId;
                tempChar.name = charact.name;
                tempChar.characteristicValue = charact.value;
                return tempChar;
              });
              return tempItem;
            });
            tempOrder.subTotal = order.subTotal;
            tempOrder.shipping = order.shipping;
            tempOrder.tax = order.tax;
            tempOrder.total = order.total;
            tempOrder.isPending = order.isPending;
            tempOrder.estimateReportId = order.estimateId;
            tempOrder.orderReportId = order.orderId;
            tempOrder.invoiceReportId = order.invoiceId
            tempOrder.status = order.status;
            return tempOrder;
          }),
        catchError(this.handleError<Order>('getOrderById'))
        );
  }

  public getOrders(currentPage: number =1 ,
      pageSize: number = 10 ,
      filters?:FilterDictionary ):Observable<OrderListResult>{

    var filtersAsObject:any = null;
    if(filters && filters?.size>0){
      filtersAsObject = {};
      filters?.forEach((value:FilterDetail[],key:string)=>{
        var tempObj = {[key]:value};
        filtersAsObject = Object.assign(filtersAsObject,tempObj);
      });
    }

    var request:ListRequest = {
      page: currentPage,
      pageSize: pageSize,
      filters:  filtersAsObject
    };
    return this.http.post<OrderListResult>(this.ordersServiceLocation,request)
      .pipe(
        map((results:any) => {
          const returnValue = new OrderListResult();
          returnValue.totalRecordSize = results.totalRecordSize;
          returnValue.data = results.data.map((order:any) => {
            const tempOrder = new OrderSearch();
            tempOrder.idValue = order.id;
            tempOrder.customerName= order.customerName;
            tempOrder.phoneNumber= order.phoneNumber;
            tempOrder.orderNumber= order.orderNumber;
            tempOrder.orderDate= new Date(order.orderDate);
            tempOrder.completedDate= new Date(order.completedDate);
            tempOrder.total= order.total;
            tempOrder.isPending= order.isPending;
            tempOrder.status = order.status;
            return tempOrder;
          });
          return returnValue;
        }),
        catchError(this.handleError<OrderListResult>('getOrders'))
      );
  }

  public createOrder(orderToCreate:Order):Observable<Order>{
    const request = this.toRequest(orderToCreate);

    return this.http.post<any>(this.orderServiceLocation,request)
      .pipe(
        map((created:any)=>this.toOrder(created,orderToCreate)),
        catchError(this.handleError<Order>('createOrder'))
      );
  }

  public cancelOrder(orderId: string | null):Observable<any> {
    if (orderId !== null){
      var requestURl = this.orderServiceLocation+'/'+ orderId;
      return this.http.delete(requestURl).pipe(catchError(this.handleError<any>('cancelOrder')));
    }
    return EMPTY;
  }

  public getCanceledOrders(currentPage: number =1 ,
      pageSize: number = 10 ,
      filters?:FilterDictionary ):Observable<OrderListResult>{

    var filtersAsObject:any = null;
    if(filters && filters?.size>0){
      filtersAsObject = {};
      filters?.forEach((value:FilterDetail[],key:string)=>{
        var tempObj = {[key]:value};
        filtersAsObject = Object.assign(filtersAsObject,tempObj);
      });
    }

    var request:ListRequest = {
      page: currentPage,
      pageSize: pageSize,
      filters:  filtersAsObject
    };
    return this.http.post<OrderListResult>(this.ordersServiceLocation + "/Canceled",request)
      .pipe(
        map((results:any) => {
          const returnValue = new OrderListResult();
          returnValue.totalRecordSize = results.totalRecordSize;
          returnValue.data = results.data.map((order:any) => {
            const tempOrder = new OrderSearch();
            tempOrder.idValue = order.id;
            tempOrder.customerName= order.customerName;
            tempOrder.phoneNumber= order.phoneNumber;
            tempOrder.orderNumber= order.orderNumber;
            tempOrder.orderDate= new Date(order.orderDate);
            tempOrder.completedDate= new Date(order.completedDate);
            tempOrder.total= order.total;
            tempOrder.isPending= order.isPending;
            tempOrder.status = order.status;
            return tempOrder;
          });
          return returnValue;
        }),
        catchError(this.handleError<OrderListResult>('getCanceledOrders'))
      );
  }

  private toOrder(created:any, submitted:Order):Order{
    const order = new Order();
    order.idValue = created.id;
    order.orderNumber = String(created.orderNumber);
    order.orderDate = new Date(created.orderDate);
    order.completedDate = created.completedDate !==null ? new Date(created.completedDate) :null;
    order.poNumber = created.poNumber ?? "";
    order.terms = created.terms ?? "";
    order.via = created.via ?? "";
    order.customerId = created.customerId ?? "";
    order.customerName = created.customer
      ? `${created.customer.firstName ?? ""} ${created.customer.lastName ?? ""}`.trim()
      : submitted.customerName;
    order.phoneNumber = created.customer ? created.customer.phoneNumber : submitted.phoneNumber;
    order.customerEmail = created.customer ? created.customer.email : submitted.customerEmail;
    order.billingAddress1 = created.billingAddress1;
    order.billingAddress2 = created.billingAddress2;
    order.billingCity = created.billingCity;
    order.billingStateCode = created.billingStateCode;
    order.billingZipCode = created.billingZipCode;
    order.shippingAddress1 = created.shippingAddress1;
    order.shippingAddress2 = created.shippingAddress2;
    order.shippingCity = created.shippingCity;
    order.shippingStateCode = created.shippingStateCode;
    order.shippingZipCode = created.shippingZipCode;
    order.status = created.status;
    order.notes  = created.notes;
    order.orderItems = (created.orderItems ?? []).map((item:any)=>{
      const orderItem = new ProductOrdered();
      orderItem.idValue = item.id;
      orderItem.name = item.name;
      orderItem.description = item.description;
      orderItem.sku = item.sku;
      orderItem.price = item.price;
      orderItem.cost = item.Cost;
      orderItem.quantity = item.quantity;
      orderItem.total = item.total;
      orderItem.options = item.options.map((option:any)=>{
        const tempOption = new ProductOption();
        tempOption.idValue = option.id;
        tempOption.productOptionId = option.productOptionId;
        tempOption.name = option.name;
        tempOption.price = option.price;
        tempOption.productId = option.productId;
        tempOption.productOptionId = option.productOptionId;
        return tempOption;
      });
      orderItem.characteristics = item.characteristics.map((charact:any)=>{
        const tempChar = new ProductCharacteristic();
        tempChar.idValue = charact.id;
        tempChar.productCharacteristicId = charact.productCharacteristicId;
        tempChar.productId = charact.productId;
        tempChar.name = charact.name;
        tempChar.characteristicValue = charact.value;
        return tempChar;
      });
      return orderItem;
    });
    order.subTotal = created.subTotal;
    order.shipping = created.shipping;
    order.tax = created.tax;
    order.total = created.total;
    order.isPending = created.isPending;
    return order;
  }

  public updateOrder(orderToUpdate:Order):Observable<any>{
    const request = {
      id: orderToUpdate.idValue,
      orderNumber: Number(orderToUpdate.orderNumber),
      ...this.toRequest(orderToUpdate)
    };

    return this.http.put<any>(this.orderServiceLocation,JSON.stringify(request),{ headers: { 'Content-Type': 'application/json' } })
      .pipe(
        catchError(this.handleError<any>('updateOrder'))
      );
  }

  public completeOrder(orderId: string | null):Observable<any>{
    if (orderId !== null){
      var requestURl = this.orderServiceLocation+'/'+ orderId +'/Complete';
      return this.http.put<any>(requestURl,null).pipe(catchError(this.handleError<any>('cancelOrder')));
    }
    return EMPTY;
  }

  private toRequest(order:Order){
    return {
      poNumber: order.poNumber,
      terms: order.terms,
      via: order.via,
      customerId: order.customerId || null,
      orderDate: order.orderDate,
      billingAddress1: order.billingAddress1,
      billingAddress2: order.billingAddress2,
      billingCity: order.billingCity,
      billingStateCode: order.billingStateCode,
      billingZipCode: order.billingZipCode,
      shippingAddress1: order.shippingAddress1,
      shippingAddress2: order.shippingAddress2,
      shippingCity: order.shippingCity,
      shippingStateCode: order.shippingStateCode,
      shippingZipCode: order.shippingZipCode,
      subTotal: order.subTotal,
      shipping: order.shipping,
      tax: order.tax,
      total: order.total,
      notes: order.notes,
      orderItems: order.orderItems.map((item:ProductOrdered)=>({
        id: item.idValue || null,
        productId: item.productId,
        name: item.name,
        description: item.description,
        sku: item.sku,
        price: item.price,
        cost: item.cost,
        quantity: item.quantity,
        total: item.total,
        options: item.options.map((option:ProductOption)=>({
          id: item.newItem === false ? option.idValue :null,
          productOptionId: item.newItem ? option.idValue:option.productOptionId,
          orderItemId: item.idValue || null,
          optionId: option.optionId,
          productId:option.productId,
          name:option.name,
          price:option.price
        })),
        Characteristics: item.characteristics.map((char:ProductCharacteristic)=>({
          id: item.newItem === false ? char.idValue :null,
          productCharacteristicId: item.newItem ? char.idValue:char.productCharacteristicId,
          orderItemId: item.idValue || null,
          productId:char.productId,
          name:char.name,
          value:char.characteristicValue
        }))
      })),
      estimateReportId: order.estimateReportId,
      orderReportId: order.orderReportId,
      invoiceReportId: order.invoiceReportId
    };
  }
}
