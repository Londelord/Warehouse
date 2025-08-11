import type { Resource } from "../Models/Resource.ts";
import axios from "axios";
import type { UnitOfMeasure } from "../Models/UnitOfMeasure.ts";
import type { Balance } from "../Models/Balance.ts";
import type { Client } from "../Models/Client.ts";
import type {
  CreateClientRequest,
  CreateReceiptRequest,
  CreateResourceRequest,
  CreateShipmentRequest,
  CreateUomRequest,
  GetReceiptsRequest,
  GetShipmentsRequest,
  UpdateReceiptRequest,
  UpdateShipmentRequest,
} from "./Contracts.ts";
import type { Receipt } from "../Models/Receipt.ts";
import type { Shipment } from "../Models/Shipment.ts";

export class BackendService {
  public static baseURl = "http://localhost:8080/";

  static async getResources(archived: boolean): Promise<Resource[]> {
    const params = new URLSearchParams();
    params.append("archived", archived.toString());

    const result = await axios.get<Resource[]>(
      BackendService.baseURl + "resources?" + params.toString(),
    );

    return result.data;
  }

  static async getUnits(archived: boolean): Promise<UnitOfMeasure[]> {
    const params = new URLSearchParams();
    params.append("archived", archived.toString());

    const result = await axios.get<UnitOfMeasure[]>(
      BackendService.baseURl + "unitsofmeasure?" + params.toString(),
    );

    return result.data;
  }

  static async getBalances(
    resourceNames: string[],
    uomNames: string[],
  ): Promise<Balance[]> {
    const params = new URLSearchParams();

    for (const i in resourceNames) {
      params.append("resourceNames", resourceNames[i]);
    }

    for (const i in uomNames) {
      params.append("unitOfMeasureNames", uomNames[i]);
    }

    const result = await axios.get<Balance[]>(
      BackendService.baseURl + "balances?" + params.toString(),
    );
    return result.data;
  }

  static async getClients(archived: boolean): Promise<Client[]> {
    const params = new URLSearchParams();
    params.append("archived", archived.toString());

    const result = await axios.get<Client[]>(
      BackendService.baseURl + "clients?" + params.toString(),
    );

    return result.data;
  }

  static async updateClient(client: Client): Promise<void> {
    await axios.put<Client>(BackendService.baseURl + "clients", client);
  }

  static async createClient(request: CreateClientRequest): Promise<void> {
    await axios.post<Client>(BackendService.baseURl + "clients", request);
  }

  static async deleteClient(id: number): Promise<void> {
    await axios.delete<Client>(
      BackendService.baseURl + "clients?id=" + id.toString(),
    );
  }

  static async createResource(request: CreateResourceRequest): Promise<void> {
    await axios.post<Resource>(BackendService.baseURl + "resources", request);
  }

  static async updateResource(resource: Resource): Promise<void> {
    await axios.put<Resource>(BackendService.baseURl + "resources", resource);
  }

  static async deleteResource(id: number): Promise<void> {
    await axios.delete<Resource>(
      BackendService.baseURl + "resources?id=" + id.toString(),
    );
  }

  static async updateUnit(uom: UnitOfMeasure): Promise<void> {
    await axios.put<UnitOfMeasure>(
      BackendService.baseURl + "unitsofmeasure",
      uom,
    );
  }

  static async deleteUnit(id: number): Promise<void> {
    await axios.delete<UnitOfMeasure>(
      BackendService.baseURl + "unitsofmeasure?id=" + id.toString(),
    );
  }

  static async createUom(request: CreateUomRequest): Promise<void> {
    await axios.post<UnitOfMeasure>(
      BackendService.baseURl + "unitsofmeasure",
      request,
    );
  }

  static async getReceipts(
    request: GetReceiptsRequest = {
      from: null,
      to: null,
      numbers: null,
      resourceNames: null,
      unitOfMeasureNames: null,
    },
  ): Promise<Receipt[]> {
    const params = new URLSearchParams();

    if (request.from !== null) params.append("from", request.from);

    if (request.to !== null) params.append("to", request.to);

    if (request.numbers !== null) {
      for (const i in request.numbers) {
        params.append("numbers", request.numbers[i]);
      }
    }

    if (request.resourceNames !== null) {
      for (const i in request.resourceNames) {
        params.append("resourceNames", request.resourceNames[i]);
      }
    }

    if (request.unitOfMeasureNames !== null) {
      for (const i in request.unitOfMeasureNames) {
        params.append("unitOfMeasureNames", request.unitOfMeasureNames[i]);
      }
    }

    const result = await axios.get<Receipt[]>(
      this.baseURl + "receipts?" + params.toString(),
    );

    return result.data;
  }

  static async createReceipt(request: CreateReceiptRequest): Promise<void> {
    await axios.post<Receipt>(BackendService.baseURl + "receipts", request);
  }

  static async updateReceipt(request: UpdateReceiptRequest): Promise<void> {
    await axios.put<Receipt>(BackendService.baseURl + "receipts", request);
  }

  static async getShipments(
    request: GetShipmentsRequest = {
      from: null,
      to: null,
      numbers: null,
      clientNames: null,
      resourceNames: null,
      unitOfMeasureNames: null,
    },
  ): Promise<Shipment[]> {
    const params = new URLSearchParams();

    if (request.from !== null) params.append("from", request.from);

    if (request.to !== null) params.append("to", request.to);

    if (request.numbers !== null) {
      for (const i in request.numbers) {
        params.append("numbers", request.numbers[i]);
      }
    }

    if (request.clientNames !== null) {
      for (const i in request.clientNames) {
        params.append("clientNames", request.clientNames[i]);
      }
    }

    if (request.resourceNames !== null) {
      for (const i in request.resourceNames) {
        params.append("resourceNames", request.resourceNames[i]);
      }
    }

    if (request.unitOfMeasureNames !== null) {
      for (const i in request.unitOfMeasureNames) {
        params.append("unitOfMeasureNames", request.unitOfMeasureNames[i]);
      }
    }

    const result = await axios.get<Shipment[]>(
      this.baseURl + "shipments?" + params.toString(),
    );

    return result.data;
  }

  static async createShipment(request: CreateShipmentRequest): Promise<void> {
    await axios.post<Shipment>(BackendService.baseURl + "shipments", request);
  }

  static async updateShipment(request: UpdateShipmentRequest): Promise<void> {
    await axios.put<Shipment>(BackendService.baseURl + "shipments", request);
  }

  static async signShipment(number: string): Promise<void> {
    await axios.post<Shipment>(BackendService.baseURl + "shipments/sign", {
      number: number,
    });
  }

  static async recallShipment(number: string): Promise<void> {
    await axios.post<Shipment>(BackendService.baseURl + "shipments/recall", {
      number: number,
    });
  }

  static async deleteReceipt(id: number): Promise<void> {
    await axios.delete<Receipt>(BackendService.baseURl + "receipts?id=" + id);
  }

  static async deleteShipment(id: number): Promise<void> {
    await axios.delete<Shipment>(BackendService.baseURl + "shipments?id=" + id);
  }
}
