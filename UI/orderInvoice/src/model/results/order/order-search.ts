import { OrderStatus } from "./orderStatus";

export class OrderSearch {
    public idValue:string="";
    public customerName:string = "";
    public phoneNumber:string="";
    public orderNumber:string="";
    public orderDate:Date = new Date();
    public completedDate:Date = new Date();
    public total:number=0;
    public isPending:boolean=true;
    public status:OrderStatus = OrderStatus.None;
}
