export enum OrderStatus {
  None = 0,
  Quoted = 1,
  Estimated = 2,
  Ordered = 3,
  Completed = 4,
  Canceled = 5,
  Invoiced = 6
}

export function orderStatusToString(status:OrderStatus):string{
  return OrderStatus[status] ?? OrderStatus[0];
}
