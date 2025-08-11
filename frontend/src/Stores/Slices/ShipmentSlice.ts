import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type {Shipment} from "../../Models/Shipment.ts";

interface ShipmentState {
  shipments: Shipment[];
  editedDocument: Shipment | null;
}

const initialState: ShipmentState = {
  shipments: [],
  editedDocument: null,
};

const ShipmentSlice = createSlice({
  name: "shipments",
  initialState,
  reducers: {
    setShipments: (state, action: PayloadAction<Shipment[]>) => {
      state.shipments = action.payload;
    },

    setEditedShipmentDocument: (state, action: PayloadAction<Shipment>) => {
      state.editedDocument = action.payload;
    },
  },
});

export const { setShipments, setEditedShipmentDocument } = ShipmentSlice.actions;

export default ShipmentSlice.reducer;
