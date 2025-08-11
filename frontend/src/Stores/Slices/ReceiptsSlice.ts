import type { Receipt } from "../../Models/Receipt.ts";
import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

interface ReceiptsState {
  receipts: Receipt[];
  editedDocument: Receipt | null;
}

const initialState: ReceiptsState = {
  receipts: [],
  editedDocument: null,
};

const ReceiptSlice = createSlice({
  name: "receipts",
  initialState,
  reducers: {
    setReceipts: (state, action: PayloadAction<Receipt[]>) => {
      state.receipts = action.payload;
    },

    setEditedReceiptDocument: (state, action: PayloadAction<Receipt>) => {
      state.editedDocument = action.payload;
    },
  },
});

export const { setReceipts, setEditedReceiptDocument } = ReceiptSlice.actions;

export default ReceiptSlice.reducer;
