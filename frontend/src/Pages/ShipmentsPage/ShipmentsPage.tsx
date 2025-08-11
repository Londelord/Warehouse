import { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { BackendService } from "../../Backend/BackendService.ts";
import {
  setEditedShipmentDocument,
  setShipments,
} from "../../Stores/Slices/ShipmentSlice.ts";
import ShipmentsFilterBar from "../../Components/ShipmentsFilterBar/ShipmentsFilterBar.tsx";
import dayjs from "dayjs";
import { useNavigate } from "react-router";
import type { RootState } from "../../Stores/Store.ts";
import type { ColumnsType } from "antd/es/table";
import { Table } from "antd";
import type { Shipment } from "../../Models/Shipment.ts";
import { StyledSpan } from "./ShipmentsPageStyles.ts";

interface TableData {
  key: string;
  number: string;
  date: string | dayjs.Dayjs;
  clientName: string;
  status: number;
  resourceName: string;
  unitOfMeasureName: string;
  quantity: number;
  resourceIndex: number;
  resourcesCount: number;
  fullShipment: Shipment;
}

const ShipmentsPage = () => {
  const dispatch = useDispatch();

  const [tableData, setTableData] = useState<TableData[]>([]);
  const navigate = useNavigate();

  const shipments = useSelector(
    (state: RootState) => state.shipments.shipments,
  );

  useEffect(() => {
    const fetch = async () => {
      try {
        const shipments = await BackendService.getShipments();
        dispatch(setShipments(shipments));
      } catch (error) {
        console.error(error);
      }
    };

    fetch();
  }, []);

  useEffect(() => {
    setTableData(
      shipments.flatMap((shipment) =>
        shipment.resources.map((res, index) => ({
          key: `${shipment.number}-${res.id}`,
          number: shipment.number,
          date: shipment.date,
          status: shipment.status,
          clientName: shipment.clientName,
          resourceName: res.resourceName,
          unitOfMeasureName: res.unitOfMeasureName,
          quantity: res.quantity,
          resourceIndex: index,
          resourcesCount: shipment.resources.length,
          fullShipment: shipment,
        })),
      ),
    );
  }, [shipments]);

  const columns: ColumnsType<TableData> = [
    {
      title: "Номер отгрузки",
      dataIndex: "number",
      key: "number",
      onCell: (record) => {
        return record.resourceIndex === 0
          ? { rowSpan: record.resourcesCount }
          : { rowSpan: 0 };
      },
    },
    {
      title: "Дата",
      dataIndex: "date",
      key: "date",
      render: (date) => <>{dayjs(date).format("DD.MM.YYYY")}</>,
      onCell: (record) => {
        return record.resourceIndex === 0
          ? { rowSpan: record.resourcesCount }
          : { rowSpan: 0 };
      },
    },
    {
      title: "Клиент",
      dataIndex: "clientName",
      key: "clientName",
      onCell: (record) => {
        return record.resourceIndex === 0
          ? { rowSpan: record.resourcesCount }
          : { rowSpan: 0 };
      },
    },
    {
      title: "Статус",
      dataIndex: "status",
      key: "status",
      render: (status) => (
        <StyledSpan status={status}>
          {status === 0 ? "Не подписан" : "Подписан"}
        </StyledSpan>
      ),
      onCell: (record) => {
        return record.resourceIndex === 0
          ? { rowSpan: record.resourcesCount }
          : { rowSpan: 0 };
      },
    },
    {
      title: "Ресурс",
      dataIndex: "resourceName",
      key: "resourceName",
    },
    {
      title: "Единица измерения",
      dataIndex: "unitOfMeasureName",
      key: "unitOfMeasureName",
    },
    {
      title: "Количество",
      dataIndex: "quantity",
      key: "quantity",
    },
  ];

  const handleOnClick = (value: TableData) => {
    dispatch(setEditedShipmentDocument(value.fullShipment));
    if (value.status === 0) navigate("edit");
    else navigate("shipment-info");
  };

  return (
    <>
      <h1>Отгрузки</h1>
      <ShipmentsFilterBar />
      <Table<TableData>
        pagination={false}
        bordered
        columns={columns}
        dataSource={tableData}
        onRow={(value) => ({ onClick: () => handleOnClick(value) })}
      />
    </>
  );
};

export default ShipmentsPage;
