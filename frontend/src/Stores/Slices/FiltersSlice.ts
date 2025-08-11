import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { UnitOfMeasure } from "../../Models/UnitOfMeasure.ts";
import type { Resource } from "../../Models/Resource.ts";

interface FilterState {
  unarchivedResources: Resource[];
  unarchivedUoms: UnitOfMeasure[];
  selectedResources: Resource[];
  selectedUoms: UnitOfMeasure[];
}

const initialState: FilterState = {
  unarchivedResources: [],
  unarchivedUoms: [],
  selectedResources: [],
  selectedUoms: [],
};

const FiltersSlice = createSlice({
  name: "balances-filters",
  initialState,
  reducers: {
    setResources: (state, action: PayloadAction<Resource[]>) => {
      state.unarchivedResources = action.payload;
    },

    setUoms: (state, action: PayloadAction<UnitOfMeasure[]>) => {
      state.unarchivedUoms = action.payload;
    },

    setSelectedResources: (state, action: PayloadAction<Resource[]>) => {
      state.selectedResources = action.payload;
    },

    setSelectedUoms: (state, action: PayloadAction<UnitOfMeasure[]>) => {
      state.selectedUoms = action.payload;
    },
  },
});

export const { setResources, setUoms, setSelectedResources, setSelectedUoms } =
  FiltersSlice.actions;

export default FiltersSlice.reducer;
