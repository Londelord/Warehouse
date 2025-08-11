import {
  FilterUnitDiv,
  MainDiv,
  StyledSelect,
} from "./BalancesFilterBarStyles.ts";
import { useDispatch, useSelector } from "react-redux";
import { useEffect, useState } from "react";
import { BackendService } from "../../Backend/BackendService.ts";
import {
  setResources,
  setSelectedResources,
  setSelectedUoms,
  setUoms,
} from "../../Stores/Slices/FiltersSlice.ts";
import type { RootState } from "../../Stores/Store.ts";
import { Button, Spin } from "antd";
import { setBalances } from "../../Stores/Slices/BalancesSlice.ts";

const BalancesFilterBar = () => {
  const dispatch = useDispatch();

  const [isLoading, setIsLoading] = useState(false);

  const selectedRecources = useSelector(
    (state: RootState) => state.filters.selectedResources,
  );
  const selectedUoms = useSelector(
    (state: RootState) => state.filters.selectedUoms,
  );
  const unarchivedResources = useSelector(
    (state: RootState) => state.filters.unarchivedResources,
  );
  const unarchivedUoms = useSelector(
    (state: RootState) => state.filters.unarchivedUoms,
  );

  useEffect(() => {
    const fetch = async () => {
      const resourceNames = await BackendService.getResources(false);
      const unitsNames = await BackendService.getUnits(false);
      dispatch(setResources(resourceNames));
      dispatch(setUoms(unitsNames));
    };

    try {
      setIsLoading(true);
      fetch();
    } catch (e) {
      console.error(e);
    } finally {
      setIsLoading(false);
    }
  }, []);

  const handleClick = async () => {
    try {
      setIsLoading(true);
      const balances = await BackendService.getBalances(
        selectedRecources.map((r) => r.name),
        selectedUoms.map((u) => u.name),
      );
      dispatch(setBalances(balances));
    } catch (e) {
      console.error(e);
    } finally {
      setIsLoading(false);
    }
  };

  const selectResourceHandle = (selectedResources: number[]) => {
    const resources = unarchivedResources.filter((r) =>
      selectedResources.some((sr) => sr === r.id),
    );
    dispatch(setSelectedResources(resources));
  };

  const selectUomHandle = (selectedUoms: number[]) => {
    const uoms = unarchivedUoms.filter((u) =>
      selectedUoms.some((su) => su === u.id),
    );
    dispatch(setSelectedUoms(uoms));
  };

  return (
    <MainDiv>
      <FilterUnitDiv>
        <label>Ресурс</label>
        <StyledSelect
          mode={"multiple"}
          options={unarchivedResources.map((b) => ({
            value: b.id,
            label: b.name,
          }))}
          placeholder="Выберите ресурсы"
          style={{ width: 300 }}
          allowClear
          loading={isLoading}
          onChange={(values: unknown) =>
            selectResourceHandle(values as number[])
          }
        />
      </FilterUnitDiv>
      <FilterUnitDiv>
        <label>Единица измерения</label>
        <StyledSelect
          mode={"multiple"}
          options={unarchivedUoms.map((b) => ({ value: b.id, label: b.name }))}
          placeholder="Выберите единицы измерения"
          style={{ width: 300 }}
          allowClear
          loading={isLoading}
          onChange={(values: unknown) => selectUomHandle(values as number[])}
        />
      </FilterUnitDiv>
      <FilterUnitDiv style={{ justifyContent: "flex-end" }}>
        <Spin spinning={isLoading} size={"default"}>
          <Button type={"primary"} onClick={handleClick}>
            Применить
          </Button>
        </Spin>
      </FilterUnitDiv>
    </MainDiv>
  );
};

export default BalancesFilterBar;
