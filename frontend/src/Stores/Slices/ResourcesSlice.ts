import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { Resource } from "../../Models/Resource.ts";

interface ResourcesState {
  activeResources: Resource[];
  archivedResources: Resource[];
}

const initialState: ResourcesState = {
  activeResources: [],
  archivedResources: [],
};

const resourcesSlice = createSlice({
  name: "resources",
  initialState,
  reducers: {
    setActiveResources: (state, action: PayloadAction<Resource[]>) => {
      state.activeResources = action.payload;
    },
    setArchivedResources: (state, action: PayloadAction<Resource[]>) => {
      state.archivedResources = action.payload;
    },
  },
});

export const { setActiveResources, setArchivedResources } =
  resourcesSlice.actions;
export default resourcesSlice.reducer;
