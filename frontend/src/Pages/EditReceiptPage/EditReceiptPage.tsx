import { StyledHeader, StyledNavigateButton } from "./EditReceiptPageStyles.ts";
import type { UpdateReceiptRequest } from "../../Backend/Contracts.ts";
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

interface EditReceiptFormRequest extends Omit<UpdateReceiptRequest, "date"> {
  date: dayjs.Dayjs;
}

const EditReceiptPage = () => {
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const editedDocument = useSelector(
    (state: RootState) => state.receipts.editedDocument,
  );

  const [form] = Form.useForm<EditReceiptFormRequest>();

  useEffect(() => {
    if (editedDocument == null) {
      navigate("/receipts");
      return;
    }

    form.setFieldsValue({
      ...editedDocument,
      date: dayjs(editedDocument.date),
    });
  }, [editedDocument, form, navigate]);

  const [api, contextHolder] = useNotification();
  const [messageApi, messageContextHolder] = message.useMessage();

  const unarchivedResources = useSelector(
    (state: RootState) => state.filters.unarchivedResources,
  );
  const unarchivedUnits = useSelector(
    (state: RootState) => state.filters.unarchivedUoms,
  );

  useEffect(() => {
    const fetch = async () => {
      try {
        const resources = await BackendService.getResources(false);
        const units = await BackendService.getUnits(false);

        dispatch(setResources(resources));
        dispatch(setUoms(units));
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

  const onFinish = async (values: EditReceiptFormRequest) => {
    try {
      const request: UpdateReceiptRequest = {
        number: values.number,
        resources: values.resources,
        date: dayjs(values.date).toISOString(),
        id: editedDocument!.id,
      };

      await BackendService.updateReceipt(request);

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

  const handleDelete = async () => {
    try {
      await BackendService.deleteReceipt(editedDocument!.id);
      navigate("/receipts");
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
          onClick={() => navigate("/receipts")}
        >
          Назад
        </StyledNavigateButton>
      </StyledHeader>

      <Form<EditReceiptFormRequest>
        form={form}
        layout="vertical"
        onFinish={onFinish}
        style={{ width: "800px" }}
      >
        <Form.Item<EditReceiptFormRequest>
          label="Номер поставки"
          name="number"
          rules={[{ required: true, message: "Номер необходим" }]}
        >
          <Input placeholder="Введите номер" />
        </Form.Item>

        <Form.Item<EditReceiptFormRequest>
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
          <div style={{ display: "flex", justifyContent: "space-between" }}>
            <Button variant={"solid"} color={"danger"} onClick={handleDelete}>
              Удалить документ
            </Button>
            <Button type="primary" htmlType="submit">
              Изменить документ
            </Button>
          </div>
        </Form.Item>
      </Form>
    </>
  );
};

export default EditReceiptPage;
