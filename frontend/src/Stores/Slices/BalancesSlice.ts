import type {Balance} from "../../Models/Balance.ts";
import {createSlice, type PayloadAction} from "@reduxjs/toolkit";

interface BalancesState {
  balances: Balance[];
}

const initialState: BalancesState = {
  balances: [],
}

const BalancesSlice = createSlice({
  name: "balances",
  initialState,
  reducers: {
    setBalances: (state, action: PayloadAction<Balance[]>) => {
      state.balances = action.payload;
    }
  }
})

export const {
  setBalances
} = BalancesSlice.actions;

export default BalancesSlice.reducer;