import { configureStore } from "@reduxjs/toolkit";
import filtersReducer from "./Slices/FiltersSlice.ts";
import balancesReducer from "./Slices/BalancesSlice.ts";
import clientsReducer from "./Slices/ClientsSlice.ts";
import resourcesReducer from "./Slices/ResourcesSlice.ts";
import uomReducer from "./Slices/UnitsOfMeasureSlice.ts";
import receiptsReducer from "./Slices/ReceiptsSlice.ts";
import shipmentReducer from "./Slices/ShipmentSlice.ts";

export const store = configureStore({
  reducer: {
    filters: filtersReducer,
    balances: balancesReducer,
    clients: clientsReducer,
    resources: resourcesReducer,
    uom: uomReducer,
    receipts: receiptsReducer,
    shipments: shipmentReducer
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
