import { OrderStatus } from "./orderStatus";
import { ProductOrdered } from "./product-ordered";

export class Order {
  public idValue:string="";
  public orderNumber:string="";
  public orderDate:Date = new Date();
  public completedDate:Date|null = new Date();
  public canceledDate:Date|null = null;
  public canceledBy:string|null = null;
  public poNumber:string = "";
  public terms:string = "";
  public via:string = "";
  public customerId:string = "";
  public customerName:string = "";
  public phoneNumber:string="";
  public customerEmail:string = "";
  public billingAddress1: string = "";
  public billingAddress2: string = "";
  public billingCity: string = "";
  public billingStateCode: string = "";
  public billingZipCode: string = "";
  public shippingAddress1: string = "";
  public shippingAddress2: string = "";
  public shippingCity: string = "";
  public shippingStateCode: string = "";
  public shippingZipCode: string = "";
  public orderItems:ProductOrdered[] = [];
  public subTotal:number=0;
  public shipping:number=0;
  public tax:number=0;
  public total:number=0;
  public isPending:boolean=true;
  public estimateReportId:string|null = null;
  public orderReportId:string|null = null;
  public invoiceReportId:string|null = null;
  public status:string = OrderStatus[OrderStatus.None];
  public notes:string|null = null;

}
