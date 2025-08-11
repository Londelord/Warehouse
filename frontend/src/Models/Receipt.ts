import type { ReceiptResource } from "./ReceiptResource";

export interface Receipt {
  id: number;
  number: string;
  date: string;
  resources: ReceiptResource[];
}