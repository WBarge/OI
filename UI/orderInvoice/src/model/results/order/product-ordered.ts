import {ProductOption} from '../product/ProductOption'

export class ProductOrdered {
  idValue!: string;
  productId!:string;
  name!: string;
  description!: string;
  nonTaxable!:boolean;
  sku!: string;
  price!: number;
  quantity!: number;
  total!: number;
  options!:ProductOption[]
}
