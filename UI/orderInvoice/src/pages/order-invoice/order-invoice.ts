import { Component, inject, OnInit, signal, ChangeDetectorRef, WritableSignal } from '@angular/core';
import { Router,ActivatedRoute } from '@angular/router';
import {CurrencyPipe} from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ConfigService } from '../../services/config/config-service';
import { OrdersService } from '../../services/order/orders-service';
import { CustomerService } from '../../services/order/customer-service';
import { ProductService } from '../../services/order/product.service'
import { NotificationService } from '../../utils/notification-service';
import { TermsService } from '../../services/order/terms-service';
import { ReportGenerationService } from '../../services/reporting/report-generation-service';
import { ReportDownloadService } from '../../services/reporting/report-download-service';
import { ReportStatusService } from '../../services/reporting/report-status-service';

import { AddressPanel } from '../../components/address-panel/address-panel';
import { CustomerSelection } from '../../components/customer-selection/customer-selection';
import { ProductSelection } from '../../components/product-selection/product-selection';

import { Configuration } from '../../model/config/configuration';
import { Address } from '../../model/order/address';
import { CustomerSearch } from '../../model/results/customer/customer-search';
import { Customer } from '../../model/results/customer/customer';
import { ProductOrdered } from '../../model/results/order/product-ordered';
import { PhoneFormatPipe } from '../../pipes/phone-format-pipe';
import { Product } from '../../model/results/product/product';
import { Order } from '../../model/results/order/order';
import { DropDownValues } from '../../model/misc/dropDownValues';
import {OrderStatus, orderStatusToString} from '../../model/results/order/orderStatus';
import { OrderMode } from '../../model/order/OrderMode';
import { LayoutService } from '../../services/layout/layout-service';


import { FieldsetModule } from 'primeng/fieldset';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { PanelModule } from 'primeng/panel';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { InputMaskModule } from 'primeng/inputmask';
import { LabelModule } from 'primeng/label';
import { DividerModule } from 'primeng/divider';
import { TableModule } from 'primeng/table';
import { Trash } from '@primeicons/angular/trash';
import { ChevronDown } from '@primeicons/angular/chevron-down';
import { ChevronRight } from '@primeicons/angular/chevron-right';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { TextareaModule } from 'primeng/textarea';
import { IftaLabelModule  } from 'primeng/iftalabel';




@Component({
  imports: [AddressPanel,
    CustomerSelection,
    ProductSelection,
    PhoneFormatPipe,
    FieldsetModule,
    SelectModule,
    DatePickerModule,
    CurrencyPipe,
    PanelModule,
    InputTextModule,
    InputNumberModule,
    InputMaskModule,
    LabelModule,
    DividerModule,
    TableModule,
    Trash,
    ChevronDown,
    ChevronRight,
    DialogModule,
    ButtonModule,
    TextareaModule,
    IftaLabelModule ,
    FormsModule],
  selector: 'app-order-invoice',
  providers:[CustomerService],
  styleUrl: './order-invoice.css',
  templateUrl: './order-invoice.html',
})
export class OrderInvoice implements OnInit {

  private configService = inject(ConfigService);
  private customerService = inject(CustomerService);
  private productService = inject(ProductService);
  private termsService = inject(TermsService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private orderService = inject(OrdersService);
  private notify=inject(NotificationService);
  private reportService = inject(ReportGenerationService);
  private reportDownloadService = inject(ReportDownloadService);
  private reportStatus = inject(ReportStatusService);
  private changeDetector = inject(ChangeDetectorRef);
  /** phone or not: the template swaps the items table for cards, and the date picker for a full screen one */
  public readonly layout = inject(LayoutService);

  public configuration = signal<Configuration | null>(null);

  //a set of toggles for the options assoicated with a product - the string will be present when toggled on
  //the string will be absent when toggled off
  //the string represents an unquie id for each option
  //a Set<string> is used so we can control multiple items - ie mulitple options for a product
  //see help functions (toggle) later in class
  public optionRows = signal<Set<string>>(new Set());
  public charRows = signal<Set<string>>(new Set());//same but for the characteristics assoicated with a product

  public oiMode: string = "Order";
  public showCustomerDialog:boolean = false;
  public showProductDialog:boolean = false;

  public termsSelected: string = "";
  public poNumber: string = "";
  public via: string = "";

  public orderId:string|null = null;
  public orderNumber: string = "";
  public orderStatus:string = OrderStatus[OrderStatus.None];
  public orderDate:Date = new Date();
  public orderCompletedDate:Date|null = null;
  public customerId:string = "";
  public customerName: string = "";
  public customerPhone: string = "555-555-5555";
  public customerEmail:string="";
  public billingAddress:Address = new Address();
  public shippingAddress:Address = new Address();
  public items:ProductOrdered[]= [];
  public subtotal: number = 0;
  public shipping: number = 0;
  public taxRate: number = 0.07; // Default tax rate, can be overridden by configuration
  public tax: number = 0;
  public total: number = 0;
  public canceledDate: Date | null = null;
  public canceledBy: string | null = null;
  public notes:string|null=null;

  public estimateReportId:string|null = null;
  public orderReportId:string|null = null;
  public invoiceReportId:string|null = null;


  public mode = signal<OrderMode>(OrderMode.New);
  public terms = signal<DropDownValues[]>([]);

  constructor() {
    this.termsService.getTerms().subscribe((results: string[]) => this.processTermsReusults(results));
  }

  ngOnInit() {
    this.configuration.set(this.configService.config);

    this.route.paramMap.subscribe(params => {
      this.orderId = params.get('id');
      const isReadOnlyRoute = this.route.snapshot.data['readOnly'];
      // Determine mode based on the presence of the ID
      if (isReadOnlyRoute ) {
        this.mode.set(OrderMode.View);
      }else  if (this.orderId) {
        this.mode.set(OrderMode.Edit);
      } else {
        this.mode.set(OrderMode.New);
      }
      this.setDefaultValues()
      if (this.orderId != null) {
        this.loadOrder(null);
      }
    });

  }

  setDefaultValues() {
    this.shipping = this.configuration()?.defaultShippingAmount || 0; // Use default shipping amount from configuration
    this.taxRate = this.configuration()?.taxRate || 0.07; // Use tax rate from configuration, default to 7%

  }

  formatOrderStatus(status: OrderStatus):string {
    return orderStatusToString(status);
  }

  //TODO: Consider refactoring the consumers of this to use the readonly signal
  public get isReadOnly(): boolean {
    return this.mode() === OrderMode.View ||  this.orderReportId !== null;
  }

  public get wasCanceled():boolean{
    return this.mode() === OrderMode.View && this.canceledDate !== null;
  }

  public get editable():boolean{
    return this.mode() === OrderMode.Edit;
  }

  public get canSubmit():boolean{
    return (!this.customerId) === false && this.items.length > 0
  }

  public get canCreateEstimateDocument():boolean{
    if (this.orderReportId !== null) {
      return false; // If the order document has been created, the estimate can no longer be created, even if the order is still editable
    }
    return this.mode() === OrderMode.Edit && this.canSubmit;
  }

  public get canDownloadEstimate():boolean{
    const status = this.reportStatus.status(this.estimateReportId);
    if (this.estimateReportId === null) {
      return false;
    }
    if (status === 'pending' || status === 'failed') {
      return false;
    }
    if (status === undefined && this.estimateReportId !== null) {
      return true;
    }
    return status === 'ready';
  }

  public get canCreateOrderDocument():boolean{
    if (this.configuration()?.forceEstimateCreation) {
      return this.estimateReportId !== null && this.canCreateEstimateDocument;
    }else{
      return this.canCreateEstimateDocument;
    }
  }

  public get canDownloadOrderDocument():boolean{
    const status = this.reportStatus.status(this.orderReportId);
    if (this.orderReportId === null) {
      return false;
    }
    if (status === 'pending' || status === 'failed') {
      return false;
    }
    if (status === undefined && this.orderReportId !== null) {
      return true;
    }
    return status === 'ready';
  }

  public get IsCompleted():boolean{
    return this.orderCompletedDate !== null;
  }

  public get canCreateInvoiceDocument():boolean{
    if (!this.IsCompleted){
      return false;
    }
    if (this.invoiceReportId !== null)
    {
      return false;
    }
    return true;
  }

  public get canDownloadInvoice():boolean{
    const status = this.reportStatus.status(this.invoiceReportId);
    if (this.invoiceReportId === null) {
      return false;
    }
    if (status === 'pending' || status === 'failed') {
      return false;
    }
    if (status === undefined && this.invoiceReportId !== null) {
      return true;
    }
    return status === 'ready';
  }

  public processTermsReusults(terms:string[]){
    if (terms.length > 0){
      const termObjects:DropDownValues[] = terms.map(term => ({ name: term, code: term }));
      this.terms.set(termObjects);
      this.termsSelected = termObjects[0].code; // Set the first term as selected by default
    }
  }

  public onQuantityChange(event:any,item:any){
    if (event != null && event != undefined){
      item.total = item.price * event;
    }
    else{
      item.total = 0;
    }
    this.calculateTotals();
  }

  public delete(productToDelete:ProductOrdered){
    if (this.isReadOnly) return;
    this.items = this.items.filter(p=>p.productId != productToDelete.productId);
    this.calculateTotals();
  }

  // Double click is the shortcut with a mouse; a finger cannot reliably double tap (browsers use it to zoom), so the
  // same two actions are also reachable from the "Add product" and "Select customer" buttons.
  public onOrderItemsDoubleClick(event: MouseEvent): void {
    this.openProductDialog();
  }

  public onCustomerDoubleClick(event: MouseEvent): void {
    this.openCustomerDialog();
  }

  public openProductDialog(): void {
    if (this.isReadOnly) return;
    this.showProductDialog = true;
  }

  public openCustomerDialog(): void {
    if (this.isReadOnly) return;
    this.showCustomerDialog = true;
  }

  public processSelectedCustomer(customer:CustomerSearch){
      this.customerService.getCustomer(customer.idValue)
          .subscribe((result:Customer)=>{
            this.customerId = result.idValue;
            this.customerName = result.firstName+" "+result.lastName;
            this.customerName = this.customerName.trim();
            this.customerPhone = result.phoneNumber;
            this.customerEmail = result.email;
            this.billingAddress = new Address();
            this.billingAddress.address1 = result.defaultBillingAddress1;
            this.billingAddress.address2 = result.defaultBillingAddress2;
            this.billingAddress.city = result.defaultBillingCity;
            this.billingAddress.stateCode = result.defaultBillingStateCode;
            this.billingAddress.zipCode = result.defaultBillingZipCode;
            this.shippingAddress = new Address();
            this.shippingAddress.address1 = result.defaultShippingAddress1;
            this.shippingAddress.address2 = result.defaultShippingAddress2;
            this.shippingAddress.city = result.defaultShippingCity;
            this.shippingAddress.stateCode = result.defaultShippingStateCode;
            this.shippingAddress.zipCode = result.defaultShippingZipCode;
          });
  }

  public processSelectedProduct(data:Product){
    const searchProduct = this.items.find(element => element.productId === data.idValue);
    if (searchProduct) {
      searchProduct.quantity += 1;
      searchProduct.total = searchProduct.price * searchProduct.quantity;
      this.calculateTotals();
      return;
    }
    else{
      this.productService.getProductById(data.idValue).subscribe((result:Product)=>{
        const tempItem:ProductOrdered = new ProductOrdered();
        tempItem.idValue = this.newGuid();
        tempItem.newItem = true;
        tempItem.productId = result.idValue;
        tempItem.name= result.name;
        tempItem.description= result.shortDescription;
        tempItem.nonTaxable = result.nonTaxable;
        tempItem.sku= result.sku;
        tempItem.price= result.price;
        tempItem.cost=result.cost;
        tempItem.quantity= 1;
        tempItem.total= (result.price * 1);
        tempItem.options = result.options;
        tempItem.characteristics = result.characteristics;
        this.items.push(tempItem);
        this.calculateTotals();
      });
    }
  }

  private newGuid(): string {
    return typeof crypto?.randomUUID === 'function'
      ? crypto.randomUUID()
      : 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, c => {
          const r = (Math.random() * 16) | 0;
          return (c === 'x' ? r : (r & 0x3) | 0x8).toString(16);
        });
  }

  //convenent wrappers to simplify using the toggles
  public toggleOptions(key: string) { this.toggle(this.optionRows, key); }
  public toggleChars(key: string) { this.toggle(this.charRows, key); }

  //the toggle logic for any toggle
  private toggle(state: WritableSignal<Set<string>>, key: string) {
    state.update(s => {
      const next = new Set(s);
      next.has(key) ? next.delete(key) : next.add(key);
      return next;
  });
}


  public calculateTotals() {
    console.log(this.items.map(item => ({
    nonTaxable: item.nonTaxable,
    total: item.total,
    })));
    this.subtotal = this.items.reduce((acc, item) => acc + item.total, 0);
    const taxableTotal = this.items.reduce((acc, item) => (item.nonTaxable !== true ? acc + item.total : acc), 0);
    this.tax = taxableTotal * this.taxRate;
    this.total = this.subtotal + this.shipping + this.tax;
  }

  public loadOrder(orderToLoad:Order|null){

    if (orderToLoad !== null && orderToLoad.idValue) {
        this.orderId = orderToLoad.idValue;
    }
    if (this.orderId === null) {
      return;
    }
    if (!orderToLoad){
      this.orderService.getOrderById(this.orderId)
      .subscribe((order:Order)=>{
        this.populateOrderFields(order);
      });
    }else{
        this.populateOrderFields(orderToLoad);
    }
  }

  public produceOrder():Order | null{
    if (!this.customerId)
    {
      this.notify.error("ERROR","A Customer must be selected!");
      return null;
    }
    if (this.items.length <1){
      this.notify.error("ERROR","At least one item must be added to the order")
      return null;
    }
    if (!this.orderDate || isNaN(new Date(this.orderDate).getTime())) {
     this.notify.error("ERROR", "A valid order date is required");
      return null;
    }
    const order:Order = new Order();
    if (this.mode() === OrderMode.Edit && this.orderId !== null)
    {
      order.idValue = this.orderId;
      order.orderNumber = this.orderNumber;
    }
    order.orderDate = this.orderDate;
    order.poNumber = this.poNumber;
    order.terms = this.termsSelected;
    order.via = this.via;
    order.customerId = this.customerId;
    order.orderItems = this.items;
    order.billingAddress1 = this.billingAddress.address1;
    order.billingAddress2 = this.billingAddress.address2;
    order.billingCity = this.billingAddress.city;
    order.billingStateCode =  this.billingAddress.stateCode;
    order.billingZipCode = this.billingAddress.zipCode;
    order.shippingAddress1 = this.shippingAddress.address1;
    order.shippingAddress2 = this.shippingAddress.address2;
    order.shippingCity = this.shippingAddress.city;
    order.shippingStateCode = this.shippingAddress.stateCode;
    order.shippingZipCode = this.shippingAddress.zipCode;
    order.subTotal = this.subtotal;
    order.shipping = this.shipping;
    order.tax = this.tax;
    order.total = this.total;
    order.estimateReportId = this.estimateReportId;
    order.orderReportId = this.orderReportId;
    order.invoiceReportId = this.invoiceReportId;
    order.notes = this.notes;
    return order;
  }

  public updateOrder(event:any){
    const orderToUpdate:Order|null = this.produceOrder();
    if (orderToUpdate !== null)
    {
      this.orderService.updateOrder(orderToUpdate).subscribe();
    }
  }

  public createOrder(event:any){
    const orderToCreate:Order|null = this.produceOrder();
    if (orderToCreate !== null)
    {
      this.orderService.createOrder(orderToCreate).subscribe((result:Order)=>{
          this.loadOrder(result);
          this.mode.set(OrderMode.Edit);
          this.changeDetector.markForCheck();   // the id is a plain field, so tell the view it changed
      });
    }
  }

  public populateOrderFields(order:Order) {
    this.orderId = order.idValue;
    this.orderNumber = order.orderNumber;
    this.orderDate = order.orderDate;
    this.poNumber = order.poNumber;
    this.termsSelected = order.terms;
    this.via = order.via;
    this.orderCompletedDate = order.completedDate;
    this.canceledDate = order.canceledDate;
    this.canceledBy = order.canceledBy;
    this.customerId = order.customerId;
    this.customerName = order.customerName;
    this.customerPhone = order.phoneNumber;
    this.customerEmail = order.customerEmail;
    this.billingAddress = new Address();
    this.billingAddress.address1 = order.billingAddress1;
    this.billingAddress.address2 = order.billingAddress2;
    this.billingAddress.city = order.billingCity;
    this.billingAddress.stateCode = order.billingStateCode;
    this.billingAddress.zipCode = order.billingZipCode;
    this.shippingAddress = new Address();
    this.shippingAddress.address1 = order.shippingAddress1;
    this.shippingAddress.address2 = order.shippingAddress2;
    this.shippingAddress.city = order.shippingCity;
    this.shippingAddress.stateCode = order.shippingStateCode;
    this.shippingAddress.zipCode = order.shippingZipCode;
    this.items = order.orderItems;
    this.subtotal = order.subTotal;
    this.shipping = order.shipping;
    this.tax = order.tax;
    this.total = order.total;
    this.estimateReportId = order.estimateReportId;
    this.orderReportId = order.orderReportId;
    this.invoiceReportId = order.invoiceReportId;
    this.orderStatus = order.status;
    this.notes = order.notes;
    this.changeDetector.markForCheck();   // plain fields, so tell the view the report ids arrived
  }

  public done(event:any){
    this.router.navigate(["/home"]);
  }

  public createEstimateDocument(event:any){
    if (!this.orderId){
      this.notify.error("ERROR","An order must be created before an estimate can be generated");
      return;
    }
    this.reportService.generateEstimateReport(this.orderId).subscribe((reportId:string)=>{
      if (typeof reportId !== 'string' || !reportId) {
        return;   // the request failed and the error handler has already told the user
      }
      this.estimateReportId = reportId;
      this.reportStatus.markPending(reportId);
      this.changeDetector.markForCheck();   // the id is a plain field, so tell the view it changed
      this.orderStatus = OrderStatus[OrderStatus.Estimated];
      const TOAST_LIFE_MS:number = 1000;
      this.notify.success("Estimate Creation","The estimate creation has been started successfully. You will be notified when the estimate is ready to download",TOAST_LIFE_MS);
      this.updateOrder(event);
    });
  }

  public createOrderDocument(event:any){
    if (!this.orderId){
      this.notify.error("ERROR","An order must be created before an order document can be generated");
      return;
    }
    this.reportService.generateOrderReport(this.orderId).subscribe((reportId:string)=>{
      if (typeof reportId !== 'string' || !reportId) {
        return;   // the request failed and the error handler has already told the user
      }
      this.orderReportId = reportId;
      this.reportStatus.markPending(reportId);
      this.changeDetector.markForCheck();   // the id is a plain field, so tell the view it changed
      this.orderStatus = OrderStatus[OrderStatus.Ordered];
      const TOAST_LIFE_MS:number = 2000;
      this.notify.success("Order Document Creation","The order document creation has been started successfully. You will be notified when the document is ready to download",TOAST_LIFE_MS);
      this.updateOrder(event);
    });
  }

  public createInvoiceDocument(event:any){
    if (!this.orderId){
      this.notify.error("ERROR","An order must be created before an invoice can be generated");
      return;
    }
    if (!this.IsCompleted){
      this.notify.error("ERROR","An order must be completed before an invoice can be generated");
      return;
    }
    this.reportService.generateInvoiceReport(this.orderId).subscribe((reportId:string)=>{
      if (typeof reportId !== 'string' || !reportId) {
        return;   // the request failed and the error handler has already told the user
      }
      this.invoiceReportId = reportId;
      this.reportStatus.markPending(reportId);
      this.changeDetector.markForCheck();   // the id is a plain field, so tell the view it changed
      this.orderStatus = OrderStatus[OrderStatus.Invoiced];
      const TOAST_LIFE_MS:number = 2000;
      this.notify.success("Order Document Creation","The order document creation has been started successfully. You will be notified when the document is ready to download",TOAST_LIFE_MS);
      this.updateOrder(event);
    });
  }

  public downloadEstimateDocument(event:any){
    if (!this.estimateReportId){
      this.notify.error("ERROR","An estimate must be created before it can be downloaded");
      return;
    }
    this.reportDownloadService.downloadReport(this.estimateReportId,`${this.orderNumber}_Estimate.pdf`).subscribe((result:boolean)=>{
      if (result){
        this.notify.success("Estimate Download","The estimate has been downloaded successfully");
      }
    });
  }

   public downloadOrderDocument(event:any){
    if (!this.orderReportId){
      this.notify.error("ERROR","An order document must be created before it can be downloaded");
      return;
    }
    this.reportDownloadService.downloadReport(this.orderReportId,`${this.orderNumber}_Order.pdf`).subscribe((result:boolean)=>{
      if (result){
        this.notify.success("Order Download","The order document has been downloaded successfully");
      }
    });
  }

  public downloadInvoiceDocument(event:any){
    if (!this.invoiceReportId){
      this.notify.error("ERROR","An invoice must be created before it can be downloaded");
      return;
    }
    this.reportDownloadService.downloadReport(this.invoiceReportId,`${this.orderNumber}_Invoice.pdf`).subscribe((result:boolean)=>{
      if (result){
        this.notify.success("Invoice Download","The invoice has been downloaded successfully");
      }
    });
  }

  public cancelOrder(event:any){
    this.orderService.cancelOrder(this.orderId).subscribe(()=>{
      this.done(event);
    });
  }

  public completeOrder(event:any){
    this.orderService.completeOrder(this.orderId).subscribe(()=>{
      this.loadOrder(null);
    });
  }

}


