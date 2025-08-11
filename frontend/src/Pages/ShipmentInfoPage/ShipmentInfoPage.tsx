import { Button, message, Table } from "antd";
import { useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { useEffect } from "react";
import { useNavigate } from "react-router";
import { ButtonsDiv, InfoDiv } from "./ShipmentsInfoPageStyles.ts";
import dayjs from "dayjs";
import { BackendService } from "../../Backend/BackendService.ts";
import { isAxiosError } from "axios";

const ShipmentInfoPage = () => {
  const navigate = useNavigate();
  const [messageApi, messageContextHolder] = message.useMessage();

  const editedDocument = useSelector(
    (state: RootState) => state.shipments.editedDocument,
  );

  useEffect(() => {
    if (editedDocument === null) navigate("/shipments");
  }, [editedDocument, navigate]);

  const columns = [
    {
      title: "Ресурс",
      dataIndex: "resourceName",
    },
    {
      title: "Единица измерения",
      dataIndex: "unitOfMeasureName",
    },
    {
      title: "Количество",
      dataIndex: "quantity",
    },
  ];

  const handleRecall = async () => {
    try {
      await BackendService.recallShipment(editedDocument!.number);
      navigate("/shipments");
    } catch (error) {
      console.error(error);
      if (isAxiosError(error)) {
        messageApi.open({
          type: "error",
          content: error.response?.data,
        });
      }
    }
  };

  return (
    <>
      {messageContextHolder}
      <h1>Отгрузка</h1>
      <ButtonsDiv>
        <Button variant={"solid"} color={"danger"} onClick={handleRecall}>
          Отозвать
        </Button>
        <Button type={"primary"} onClick={() => navigate("/shipments")}>
          Вернуться
        </Button>
      </ButtonsDiv>
      <InfoDiv>
        <label>Номер: {editedDocument!.number}</label>
        <label>Клиент: {editedDocument!.clientName}</label>
        <label>Дата: {dayjs(editedDocument!.date).format("DD.MM.YY")}</label>
        <Table
          columns={columns}
          dataSource={editedDocument!.resources}
          pagination={false}
          style={{ width: "500px" }}
        ></Table>
      </InfoDiv>
    </>
  );
};

export default ShipmentInfoPage;
