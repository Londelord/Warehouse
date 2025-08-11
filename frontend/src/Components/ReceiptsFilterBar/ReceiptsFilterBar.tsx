import {
  FilterUnitDiv,
  MainDiv,
  StyledSelect,
} from "./ReceiptsFilterBarStyles.ts";
import { useDispatch, useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { Button, DatePicker, Spin } from "antd";
const { RangePicker } = DatePicker;
import dayjs from "dayjs";
import minMax from "dayjs/plugin/minMax";
import { useEffect, useState } from "react";
import type { GetReceiptsRequest } from "../../Backend/Contracts.ts";
import { BackendService } from "../../Backend/BackendService.ts";
import { setReceipts } from "../../Stores/Slices/ReceiptsSlice.ts";
import {useNavigate} from "react-router";

dayjs.extend(minMax);

const displayFormat = "DD.MM.YYYY";

const ReceiptsFilterBar = () => {
  const dispatch = useDispatch();
  const receipts = useSelector((state: RootState) => state.receipts.receipts);

  const navigate = useNavigate();

  const [uniqueResources, setUniqueResources] = useState<
    { value: number; label: string }[]
  >([]);
  const [uniqueUnits, setUniqueUnits] = useState<
    { value: number; label: string }[]
  >([]);

  const [loading, setLoading] = useState<boolean>(false);
  const [autoSetRange, setAutoSetRange] = useState(true);

  const [selectedNumbers, setSelectedNumbers] = useState<string[]>([]);
  const [selectedUnits, setSelectedUnits] = useState<string[]>([]);
  const [selectedResources, setSelectedResources] = useState<string[]>([]);
  const [range, setRange] = useState<[dayjs.Dayjs, dayjs.Dayjs] | undefined>(
    undefined,
  );

  useEffect(() => {
    if (receipts.length > 0 && autoSetRange) {
      const dates = receipts
        .map((r) => dayjs(r.date))
        .filter((d) => d.isValid());

      if (dates.length > 0) {
        const minDate = dayjs.min(dates)!;
        const maxDate = dayjs.max(dates)!;
        setRange([minDate, maxDate]);
      }
    }
  }, [receipts, autoSetRange]);

  useEffect(() => {
    const allResources = receipts.flatMap((receipt) =>
      receipt.resources.map((resource) => ({
        value: resource.id,
        label: resource.resourceName,
      })),
    );

    const uniqRes = Array.from(
      new Map(allResources.map((item) => [item.label, item])).values(),
    );

    setUniqueResources(uniqRes);

    const allUnits = receipts.flatMap((receipt) =>
      receipt.resources.map((resource) => ({
        value: resource.id,
        label: resource.unitOfMeasureName,
      })),
    );

    const uniqUnits = Array.from(
      new Map(allUnits.map((item) => [item.label, item])).values(),
    );

    setUniqueUnits(uniqUnits);
  }, [receipts]);

  const filterHandle = async () => {
    try {
      setLoading(true);
      const request: GetReceiptsRequest = {
        numbers: selectedNumbers.length === 0 ? null : selectedNumbers,
        unitOfMeasureNames: selectedUnits.length === 0 ? null : selectedUnits,
        resourceNames:
          selectedResources.length === 0 ? null : selectedResources,
        from: range === undefined ? null : range[0].toISOString(),
        to: range === undefined ? null : range[1].toISOString(),
      };

      const receipts = await BackendService.getReceipts(request);
      dispatch(setReceipts(receipts));
      setRange(undefined);
      setAutoSetRange(false);
      setLoading(false);
    } catch (error) {
      console.error(error);
    }
  };

  const onResourcesChange = (values: number[]) => {
    setSelectedResources(
      values
        .map((val) => {
          const found = uniqueResources.find((item) => item.value === val);
          return found ? found.label : "";
        })
        .filter(Boolean),
    );
  };

  const onUnitChange = (values: number[]) => {
    setSelectedUnits(
      values
        .map((val) => {
          const found = uniqueUnits.find((item) => item.value === val);
          return found ? found.label : "";
        })
        .filter(Boolean),
    );
  };

  const onNumberChange = (values: number[]) => {
    setSelectedNumbers(
      values
        .map((val) => {
          const found = receipts.find((item) => item.id === val);
          return found ? found.number : "";
        })
        .filter(Boolean),
    );
  }

  const addHandle = async () => {
    navigate("/receipts/create");
  };

  return (
    <div>
      <MainDiv>
        <FilterUnitDiv>
          <label>Период</label>
          <RangePicker
            value={range}
            format={displayFormat}
            onChange={(dates) => {
              if (dates && dates[0] && dates[1]) {
                setRange([dates[0], dates[1]]);
              } else {
                setRange(undefined);
              }
            }}
            style={{ width: 300, marginTop: 8 }}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Номер поступления</label>
          <StyledSelect
            mode={"multiple"}
            options={receipts.map((r) => ({
              value: r.id,
              label: r.number,
            }))}
            placeholder="Выберите номера документов"
            style={{ width: 300 }}
            allowClear
            onChange={(values) => onNumberChange(values as number[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Ресурсы</label>
          <StyledSelect
            mode={"multiple"}
            options={uniqueResources}
            placeholder="Выберите ресурсы"
            style={{ width: 300 }}
            allowClear
            onChange={(values) => onResourcesChange(values as number[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Единицы измерения</label>
          <StyledSelect
            mode={"multiple"}
            options={uniqueUnits}
            placeholder="Выберите единицы измерения"
            style={{ width: 300 }}
            allowClear
            onChange={(values) => onUnitChange(values as number[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv style={{ justifyContent: "flex-end" }}>
          <Spin spinning={loading} size={"default"}>
            <Button type={"primary"} onClick={filterHandle}>
              Применить
            </Button>
          </Spin>
        </FilterUnitDiv>
        <FilterUnitDiv style={{ justifyContent: "flex-end" }}>
          <Spin spinning={loading} size={"default"}>
            <Button color={"purple"} variant={"solid"} onClick={addHandle}>
              Добавить
            </Button>
          </Spin>
        </FilterUnitDiv>
      </MainDiv>
    </div>
  );
};

export default ReceiptsFilterBar;
