import {ProductOption} from '../product/ProductOption'
import { ProductCharacteristic } from "../product/product-characteristic";

export class ProductOrdered {
  idValue!: string;
  newItem!:boolean;
  productId!:string;
  name!: string;
  description!: string;
  nonTaxable!:boolean;
  sku!: string;
  price!: number;
  quantity!: number;
  total!: number;
  options!:ProductOption[];
  characteristics!:ProductCharacteristic[];

}
