import { useEffect, useState } from "react";
import { BackendService } from "../../Backend/BackendService.ts";
import ReceiptsFilterBar from "../../Components/ReceiptsFilterBar/ReceiptsFilterBar.tsx";
import { useDispatch, useSelector } from "react-redux";
import {
  setEditedReceiptDocument,
  setReceipts,
} from "../../Stores/Slices/ReceiptsSlice.ts";
import type { RootState } from "../../Stores/Store.ts";
import { Table } from "antd";
import type { ColumnsType } from "antd/es/table";
import dayjs from "dayjs";
import { useNavigate } from "react-router";
import type { Receipt } from "../../Models/Receipt.ts";

interface TableData {
  key: string;
  number: string;
  date: string | dayjs.Dayjs;
  resourceName: string;
  unitOfMeasureName: string;
  quantity: number;
  resourceIndex: number;
  resourcesCount: number;
  fullReceipt: Receipt;
}

const ReceiptsPage = () => {
  const dispatch = useDispatch();

  const navigate = useNavigate();

  const receipts = useSelector((state: RootState) => state.receipts.receipts);

  const [tableData, setTableData] = useState<TableData[]>([]);

  useEffect(() => {
    setTableData(
      receipts.flatMap((receipt) => {
        if (receipt.resources.length === 0) {
          return [{
            key: `${receipt.number}-empty`,
            number: receipt.number,
            date: receipt.date,
            resourceName: 'Нет данных',
            unitOfMeasureName: 'Нет данных',
            quantity: 0,
            resourceIndex: 0,
            resourcesCount: 1,
            fullReceipt: receipt,
          }];
        }

        return receipt.resources.map((res, index) => ({
          key: `${receipt.number}-${res.id}`,
          number: receipt.number,
          date: receipt.date,
          resourceName: res.resourceName,
          unitOfMeasureName: res.unitOfMeasureName,
          quantity: res.quantity,
          resourceIndex: index,
          resourcesCount: receipt.resources.length,
          fullReceipt: receipt,
        }));
      }),
    );
  }, [receipts]);

  useEffect(() => {
    const fetch = async () => {
      const receipts = await BackendService.getReceipts();
      dispatch(setReceipts(receipts));
    };

    try {
      fetch();
    } catch (error) {
      console.error(error);
    }
  }, []);

  const columns: ColumnsType<TableData> = [
    {
      title: "Номер поступления",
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
    dispatch(setEditedReceiptDocument(value.fullReceipt));
    navigate("edit");
  };

  return (
    <>
      <h1>Поступления</h1>
      <ReceiptsFilterBar />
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

export default ReceiptsPage;
