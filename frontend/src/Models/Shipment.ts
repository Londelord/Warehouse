import type {ShipmentResource} from "./ShipmentResource.ts";

export interface Shipment {
  id: number;
  number: string;
  status: number;
  clientName: string;
  date: string;
  resources: ShipmentResource[];
}