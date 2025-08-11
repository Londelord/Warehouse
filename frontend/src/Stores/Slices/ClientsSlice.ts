import type { Client } from "../../Models/Client";
import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

interface ClientsState {
  activeClients: Client[];
  archivedClients: Client[];
}

const initialState: ClientsState = {
  activeClients: [],
  archivedClients: [],
};

const clientsSlice = createSlice({
  name: "clients",
  initialState,
  reducers: {
    setActiveClients: (state, action: PayloadAction<Client[]>) => {
      state.activeClients = action.payload;
    },
    setArchivedClients: (state, action: PayloadAction<Client[]>) => {
      state.archivedClients = action.payload;
    }
  },
});

export const { setActiveClients, setArchivedClients } = clientsSlice.actions;
export default clientsSlice.reducer;
