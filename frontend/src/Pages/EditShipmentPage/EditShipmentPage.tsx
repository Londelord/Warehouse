import {
  StyledHeader,
  StyledNavigateButton,
} from "./EditShipmentPageStyles.ts";
import type { UpdateShipmentRequest } from "../../Backend/Contracts.ts";
import dayjs from "dayjs";
import {
  Button,
  DatePicker,
  Form,
  Input,
  InputNumber,
  message,
  Select,
  Space,
} from "antd";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import { BackendService } from "../../Backend/BackendService.ts";
import useNotification from "antd/es/notification/useNotification";
import { isAxiosError } from "axios";
import { useNavigate } from "react-router";
import type { RootState } from "../../Stores/Store.ts";
import { useDispatch, useSelector } from "react-redux";
import { useEffect } from "react";
import { setActiveClients } from "../../Stores/Slices/ClientsSlice.ts";
import { setBalances } from "../../Stores/Slices/BalancesSlice.ts";

interface EditShipmentFormRequest extends Omit<UpdateShipmentRequest, "date"> {
  date: dayjs.Dayjs;
}

const EditShipmentPage = () => {
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const editedDocument = useSelector(
    (state: RootState) => state.shipments.editedDocument,
  );

  const [form] = Form.useForm<EditShipmentFormRequest>();

  useEffect(() => {
    if (editedDocument == null) {
      navigate("/shipments");
      return;
    }

    form.setFieldsValue({
      ...editedDocument,
      client: editedDocument.clientName,
      date: dayjs(editedDocument.date),
    });
  }, [editedDocument, form, navigate]);

  const [api, contextHolder] = useNotification();
  const [messageApi, messageContextHolder] = message.useMessage();

  const unarchivedClients = useSelector(
    (state: RootState) => state.clients.activeClients,
  );
  const balances = useSelector((state: RootState) => state.balances.balances);

  useEffect(() => {
    const fetch = async () => {
      try {
        const clients = await BackendService.getClients(false);
        const balances = await BackendService.getBalances(
          editedDocument!.resources.map((r) => r.resourceName),
          editedDocument!.resources.map((r) => r.unitOfMeasureName),
        );

        dispatch(setActiveClients(clients));
        dispatch(setBalances(balances));
      } catch (error) {
        console.error(error);
        messageApi.open({
          type: "error",
          content: "Ошибка соединения с сервером",
        });
      }
    };

    fetch();
  }, []);

  const onFinish = async (values: EditShipmentFormRequest) => {
    try {
      const request: UpdateShipmentRequest = {
        number: values.number,
        resources: values.resources,
        client: values.client,
        date: dayjs(values.date).toISOString(),
        id: editedDocument!.id,
      };

      await BackendService.updateShipment(request);

      api.success({
        message: "Успех",
        description: `Документ с номером "${request.number}" успешно обновлен`,
        icon: <CheckCircleOutlined style={{ color: "green" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    } catch (error) {
      console.error(error);
      if (isAxiosError(error)) {
        api.error({
          message: "Ошибка",
          description: error.response?.data,
          icon: <CloseCircleOutlined style={{ color: "red" }} />,
          placement: "bottomRight",
          showProgress: true,
        });
      }
    }
  };

  const handleSign = async () => {
    try {
      await BackendService.signShipment(editedDocument!.number);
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

  const handleDelete = async () => {
    try {
      await BackendService.deleteShipment(editedDocument!.id);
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
      {contextHolder}
      {messageContextHolder}
      <StyledHeader>
        <h1>Изменить документ</h1>
        <StyledNavigateButton
          variant={"outlined"}
          color={"primary"}
          onClick={() => navigate("/shipments")}
        >
          Назад
        </StyledNavigateButton>
      </StyledHeader>

      <Form<EditShipmentFormRequest>
        form={form}
        layout="vertical"
        onFinish={onFinish}
        style={{ width: "800px" }}
      >
        <Form.Item<EditShipmentFormRequest>
          label="Номер поставки"
          name="number"
          rules={[{ required: true, message: "Номер необходим" }]}
        >
          <Input placeholder="Введите номер" />
        </Form.Item>

        <Form.Item<EditShipmentFormRequest>
          label="Клиент"
          name="client"
          rules={[{ required: true, message: "Номер необходим" }]}
        >
          <Select
            options={unarchivedClients.map((b) => ({
              value: b.name,
              label: b.name,
            }))}
            placeholder="Клиент"
            style={{ width: "100%", minWidth: 200 }}
          />
        </Form.Item>

        <Form.Item<EditShipmentFormRequest>
          label="Дата"
          name="date"
          rules={[{ required: true, message: "Дата необходима" }]}
        >
          <DatePicker
            placeholder={"Выберите дату"}
            style={{ width: "100%" }}
            format={"DD.MM.YYYY"}
          />
        </Form.Item>

        <Form.List name="resources">
          {(fields) => (
            <>
              {fields.map(({ key, name, ...restField }) => (
                <Space
                  key={key}
                  style={{ display: "flex", marginBottom: 8 }}
                  size="middle"
                  align="baseline"
                >
                  <Form.Item
                    {...restField}
                    name={[name, "resourceName"]}
                    style={{ flex: 1 }}
                  >
                    <label
                      style={{ width: "100%", minWidth: 200, fontSize: 16 }}
                    >
                      {form.getFieldValue(["resources", name, "resourceName"])}
                    </label>
                  </Form.Item>

                  <Form.Item
                    {...restField}
                    name={[name, "unitOfMeasureName"]}
                    style={{ flex: 1 }}
                  >
                    <label
                      style={{ width: "100%", minWidth: 200, fontSize: 16 }}
                    >
                      {form.getFieldValue([
                        "resources",
                        name,
                        "unitOfMeasureName",
                      ])}
                    </label>
                  </Form.Item>

                  <Form.Item
                    {...restField}
                    name={[name, "quantity"]}
                    rules={[
                      { required: true, message: "Количество необходимо" },
                      {
                        type: "number",
                        min: 0.0001,
                        message: "Не может быть отрицательным",
                      },
                    ]}
                    style={{ flex: 1 }}
                  >
                    <InputNumber
                      placeholder="Количество"
                      min={0.0001}
                      style={{ width: "100%" }}
                    />
                  </Form.Item>
                  <Form.Item style={{ flex: 1 }}>
                    <label style={{ fontSize: 16 }}>
                      Доступно:{" "}
                      {balances.find(
                        (b) =>
                          b.resourceName ===
                          form.getFieldValue([
                            "resources",
                            name,
                            "resourceName",
                          ]),
                      )?.quantity || 0}
                    </label>
                  </Form.Item>
                </Space>
              ))}
            </>
          )}
        </Form.List>

        <Form.Item>
          <div style={{ display: "flex" }}>
            <Button variant={"solid"} color={"danger"} onClick={handleDelete}>
              Удалить документ
            </Button>
            <Button style={{marginLeft: "auto"}} type="primary" htmlType="submit">
              Изменить документ
            </Button>
            <Button
              onClick={handleSign}
              style={{ marginLeft: 16 }}
              variant={"solid"}
              color={"purple"}
            >
              Подписать
            </Button>
          </div>
        </Form.Item>
      </Form>
    </>
  );
};

export default EditShipmentPage;
