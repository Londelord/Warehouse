export interface CreateClientRequest {
  name: string;
  address: string;
}

export interface CreateResourceRequest {
  name: string;
}

export interface CreateUomRequest {
  name: string;
}

export interface GetReceiptsRequest {
  from: string | null;
  to: string | null;
  numbers: string[] | null;
  resourceNames: string[] | null;
  unitOfMeasureNames: string[] | null;
}

export interface GetShipmentsRequest {
  from: string | null;
  to: string | null;
  numbers: string[] | null;
  clientNames: string[] | null;
  resourceNames: string[] | null;
  unitOfMeasureNames: string[] | null;
}

export interface CreateReceiptRequest {
  number: string;
  date: string;
  resources: CreateReceiptResource[];
}

export interface UpdateReceiptRequest {
  id: number;
  number: string;
  date: string;
  resources: CreateReceiptResource[];
}

export interface CreateReceiptResource {
  resourceName: string;
  unitOfMeasureName: string;
  quantity: number;
}

export interface CreateShipmentRequest {
  number: string;
  clientName: string;
  date: string;
  resources: CreateShipmentResource[];
}

export interface UpdateShipmentRequest {
  id: number;
  number: string;
  client: string;
  date: string;
  resources: CreateShipmentResource[];
}

export interface CreateShipmentResource {
  resourceName: string;
  unitOfMeasureName: string;
  quantity: number;
}