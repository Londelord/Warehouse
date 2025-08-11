import {
  StyledHeader,
  StyledNavigateButton,
} from "./CreateShipmentPageStyles.ts";
import type { CreateShipmentRequest } from "../../Backend/Contracts.ts";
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
import {
  CheckCircleOutlined,
  CloseCircleOutlined,
  MinusCircleOutlined,
  PlusOutlined,
} from "@ant-design/icons";
import { BackendService } from "../../Backend/BackendService.ts";
import useNotification from "antd/es/notification/useNotification";
import { isAxiosError } from "axios";
import { useNavigate } from "react-router";
import type { RootState } from "../../Stores/Store.ts";
import { useDispatch, useSelector } from "react-redux";
import { useEffect } from "react";
import { setResources, setUoms } from "../../Stores/Slices/FiltersSlice.ts";
import { setActiveClients } from "../../Stores/Slices/ClientsSlice.ts";

const CreateShipmentPage = () => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<CreateShipmentRequest>();

  const [api, contextHolder] = useNotification();
  const [messageApi, messageContextHolder] = message.useMessage();

  const navigate = useNavigate();

  const unarchivedResources = useSelector(
    (state: RootState) => state.filters.unarchivedResources,
  );
  const unarchivedUnits = useSelector(
    (state: RootState) => state.filters.unarchivedUoms,
  );
  const unarchivedClients = useSelector(
    (state: RootState) => state.clients.activeClients,
  );

  useEffect(() => {
    const fetch = async () => {
      try {
        const resources = await BackendService.getResources(false);
        const units = await BackendService.getUnits(false);
        const clients = await BackendService.getClients(false);

        dispatch(setResources(resources));
        dispatch(setUoms(units));
        dispatch(setActiveClients(clients));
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

  const onFinish = async (values: CreateShipmentRequest) => {
    if (values.resources === undefined) {
      messageApi.error("Список ресурсов документа отгрузки не может быть пустой");
      return;
    }

    try {
      const request: CreateShipmentRequest = {
        ...values,
        date: dayjs(values.date).toISOString(),
      };

      await BackendService.createShipment(request);

      api.success({
        message: "Успех",
        description: `Документ с номером "${request.number}" успешно создан`,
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

  return (
    <>
      {contextHolder}
      {messageContextHolder}
      <StyledHeader>
        <h1>Добавить отгрузку</h1>
        <StyledNavigateButton
          variant={"outlined"}
          color={"primary"}
          onClick={() => navigate("/shipments")}
        >
          Назад
        </StyledNavigateButton>
      </StyledHeader>

      <Form<CreateShipmentRequest>
        form={form}
        layout="vertical"
        onFinish={onFinish}
        style={{ width: "800px" }}
      >
        <Form.Item<CreateShipmentRequest>
          label="Номер отгрузки"
          name="number"
          rules={[{ required: true, message: "Номер необходим" }]}
        >
          <Input placeholder="Введите номер" />
        </Form.Item>

        <Form.Item<CreateShipmentRequest>
          label="Клиент"
          name="clientName"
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

        <Form.Item<CreateShipmentRequest>
          label="Дата"
          name="date"
          rules={[{ required: true, message: "Дата необходима" }]}
        >
          <DatePicker placeholder={"Выберите дату"} style={{ width: "100%" }} />
        </Form.Item>

        <Form.List name="resources">
          {(fields, { add, remove }) => (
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
                    rules={[
                      {
                        required: true,
                        message: "Наименование ресурса необходимо",
                      },
                    ]}
                    style={{ flex: 1 }}
                  >
                    <Select
                      options={unarchivedResources.map((b) => ({
                        value: b.name,
                        label: b.name,
                      }))}
                      placeholder="Наименование ресурса"
                      style={{ width: "100%", minWidth: 200 }}
                    />
                  </Form.Item>

                  <Form.Item
                    {...restField}
                    name={[name, "unitOfMeasureName"]}
                    rules={[
                      {
                        required: true,
                        message: "Наименование единицы измерения необходимо",
                      },
                    ]}
                    style={{ flex: 1 }}
                  >
                    <Select
                      options={unarchivedUnits.map((b) => ({
                        value: b.name,
                        label: b.name,
                      }))}
                      placeholder="Наименование единицы измерения"
                      style={{ width: "100%", minWidth: 200 }}
                    />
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
                  <MinusCircleOutlined
                    onClick={() => remove(name)}
                    style={{ fontSize: 18, color: "red" }}
                  />
                </Space>
              ))}
              <Form.Item>
                <Button
                  type="dashed"
                  onClick={() => add()}
                  icon={<PlusOutlined />}
                  block
                >
                  Добавить ресурс
                </Button>
              </Form.Item>
            </>
          )}
        </Form.List>

        <Form.Item>
          <Button type="primary" htmlType="submit">
            Создать поступление
          </Button>
        </Form.Item>
      </Form>
    </>
  );
};

export default CreateShipmentPage;
