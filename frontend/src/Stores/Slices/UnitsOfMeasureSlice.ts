import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type { UnitOfMeasure } from "../../Models/UnitOfMeasure.ts";

interface UomState {
  activeUom: UnitOfMeasure[];
  archivedUom: UnitOfMeasure[];
}

const initialState: UomState = {
  activeUom: [],
  archivedUom: [],
};

const uomSlice = createSlice({
  name: "unitsOfMeasure",
  initialState,
  reducers: {
    setActiveUom: (state, action: PayloadAction<UnitOfMeasure[]>) => {
      state.activeUom = action.payload;
    },
    setArchivedUom: (state, action: PayloadAction<UnitOfMeasure[]>) => {
      state.archivedUom = action.payload;
    },
  },
});

export const { setActiveUom, setArchivedUom } = uomSlice.actions;
export default uomSlice.reducer;
