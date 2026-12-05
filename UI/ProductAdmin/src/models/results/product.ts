import { ProductCharacteristic } from "./product-characteristic";
import { ProductSell } from "./product-sell";
import { ProductOption } from "./ProductOption";

export class Product {
    idValue!: string;
    name!: string;
    shortDescription!: string;
    sku!: string;
    basePrice!:number;
    price!: number;
    baseCost!:number;
    cost!:number;
    estimated!:number;
    description!: string;
    nonTaxable!:boolean;
    options!: ProductOption[];
    characteristics!:ProductCharacteristic[];
    sells!:ProductSell[];
}
