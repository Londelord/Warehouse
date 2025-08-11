import {
  FilterUnitDiv,
  MainDiv,
  StyledSelect,
} from "./ShipmentsFilterBarStyles.ts";
import { useDispatch, useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { Button, DatePicker, Spin } from "antd";
import dayjs from "dayjs";
import minMax from "dayjs/plugin/minMax";
import { useEffect, useState } from "react";
import type { GetShipmentsRequest } from "../../Backend/Contracts.ts";
import { BackendService } from "../../Backend/BackendService.ts";
import { useNavigate } from "react-router";
import { setShipments } from "../../Stores/Slices/ShipmentSlice.ts";
const { RangePicker } = DatePicker;

dayjs.extend(minMax);

const displayFormat = "DD.MM.YYYY";

const ShipmentsFilterBar = () => {
  const dispatch = useDispatch();
  const shipment = useSelector((state: RootState) => state.shipments.shipments);

  const navigate = useNavigate();

  const [uniqueResources, setUniqueResources] = useState<string[]>([]);
  const [uniqueUnits, setUniqueUnits] = useState<string[]>([]);
  const [uniqueClients, setUniqueClients] = useState<string[]>([]);

  const [loading, setLoading] = useState<boolean>(false);
  const [autoSetRange, setAutoSetRange] = useState(true);

  const [selectedNumbers, setSelectedNumbers] = useState<string[]>([]);
  const [selectedUnits, setSelectedUnits] = useState<string[]>([]);
  const [selectedResources, setSelectedResources] = useState<string[]>([]);
  const [selectedClients, setSelectedClients] = useState<string[]>([]);
  const [range, setRange] = useState<[dayjs.Dayjs, dayjs.Dayjs] | undefined>(
    undefined,
  );

  useEffect(() => {
    if (shipment.length > 0 && autoSetRange) {
      const dates = shipment
        .map((r) => dayjs(r.date))
        .filter((d) => d.isValid());

      if (dates.length > 0) {
        const minDate = dayjs.min(dates)!;
        const maxDate = dayjs.max(dates)!;
        setRange([minDate, maxDate]);
      }
    }
  }, [shipment, autoSetRange]);

  useEffect(() => {
    const allResources = shipment.flatMap((receipt) =>
      receipt.resources.map((resource) => resource.resourceName),
    );
    const uniqRes = [...new Set(allResources)];
    setUniqueResources(uniqRes);

    const allUnits = shipment.flatMap((receipt) =>
      receipt.resources.map((resource) => resource.unitOfMeasureName),
    );
    const uniqUnits = [...new Set(allUnits)];
    setUniqueUnits(uniqUnits);

    const allClients = shipment.map((s) => s.clientName);
    const uniqClients = [...new Set(allClients)];
    setUniqueClients(uniqClients);
  }, [shipment]);

  const filterHandle = async () => {
    try {
      setLoading(true);
      const request: GetShipmentsRequest = {
        numbers: selectedNumbers.length === 0 ? null : selectedNumbers,
        clientNames: selectedClients.length === 0 ? null : selectedClients,
        unitOfMeasureNames: selectedUnits.length === 0 ? null : selectedUnits,
        resourceNames:
          selectedResources.length === 0 ? null : selectedResources,
        from: range === undefined ? null : range[0].toISOString(),
        to: range === undefined ? null : range[1].toISOString(),
      };

      const receipts = await BackendService.getShipments(request);
      dispatch(setShipments(receipts));
      setRange(undefined);
      setAutoSetRange(false);
      setLoading(false);
    } catch (error) {
      console.error(error);
    }
  };

  const addHandle = async () => {
    navigate("create");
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
          <label>Номера поступления</label>
          <StyledSelect
            mode={"multiple"}
            options={shipment.map((s) => ({
              value: s.number,
              label: s.number,
            }))}
            placeholder="Выберите номера документов"
            style={{ width: 200 }}
            allowClear
            onChange={(values) => setSelectedNumbers(values as string[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Клиенты</label>
          <StyledSelect
            mode={"multiple"}
            options={uniqueClients.map((c) => ({
              value: c,
              label: c,
            }))}
            placeholder="Выберите номера документов"
            style={{ width: 200 }}
            allowClear
            onChange={(values) => setSelectedClients(values as string[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Ресурсы</label>
          <StyledSelect
            mode={"multiple"}
            options={uniqueResources.map((r) => ({
              value: r,
              label: r,
            }))}
            placeholder="Выберите ресурсы"
            style={{ width: 200 }}
            allowClear
            onChange={(values) => setSelectedResources(values as string[])}
          />
        </FilterUnitDiv>
        <FilterUnitDiv>
          <label>Единицы измерения</label>
          <StyledSelect
            mode={"multiple"}
            options={uniqueUnits.map((u) => ({
              value: u,
              label: u,
            }))}
            placeholder="Выберите единицы измерения"
            style={{ width: 200 }}
            allowClear
            onChange={(values) => setSelectedUnits(values as string[])}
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

export default ShipmentsFilterBar;
