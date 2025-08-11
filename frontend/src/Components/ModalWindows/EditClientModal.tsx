import {
  Button,
  Checkbox,
  Form,
  type FormProps,
  Input,
  Modal,
  notification,
} from "antd";
import type { Client } from "../../Models/Client.ts";
import { useEffect } from "react";
import { BackendService } from "../../Backend/BackendService.ts";
import { useDispatch } from "react-redux";
import {
  setActiveClients,
  setArchivedClients,
} from "../../Stores/Slices/ClientsSlice.ts";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import { isAxiosError } from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
  setClientNull: (client: Client | null) => void;
  client: Client | null;
  openArchived: boolean;
}

const EditClientModal = ({
  open,
  setOpen,
  setClientNull,
  client,
  openArchived,
}: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<Client>();

  const [api, contextHolder] = notification.useNotification();

  const editClientCancel = () => {
    setClientNull(null);
    setOpen(false);
  };

  useEffect(() => {
    if (client) {
      form.setFieldsValue({
        name: client.name,
        address: client.address,
        isActive: client.isActive,
      });
    } else {
      form.resetFields();
    }
  }, [client, form]);

  const onFinish: FormProps<Client>["onFinish"] = async (values) => {
    try {
      const fullClient = {
        ...values,
        id: client?.id,
      } as Client;

      await BackendService.updateClient(fullClient);
      const clients = await BackendService.getClients(openArchived);
      if (openArchived) dispatch(setArchivedClients(clients));
      else dispatch(setActiveClients(clients));
      editClientCancel();

      api.success({
        message: "Успех",
        description: `Пользователь успешно изменен`,
        icon: <CheckCircleOutlined style={{ color: "green" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    } catch (error) {
      console.error(error);

      api.error({
        message: "Ошибка",
        description: `Пользователь не может быть изменен`,
        icon: <CloseCircleOutlined style={{ color: "red" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    }
  };

  const handleDelete = async () => {
    try {
      await BackendService.deleteClient(client!.id);
      const clients = await BackendService.getClients(false);
      dispatch(setActiveClients(clients));
      editClientCancel();
      api.success({
        message: "Успех",
        description: `Клиент успешно удален`,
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
      <Modal
        open={open}
        title={"Изменить пользователя"}
        onCancel={editClientCancel}
        footer={[
          <div
            style={{
              display: "flex",
              justifyContent: "space-between",
              width: "100%",
            }}
          >
            <Button key="delete" danger onClick={handleDelete}>
              Удалить
            </Button>
            <div style={{ display: "flex", gap: 16 }}>
              <Button key="cancel" onClick={editClientCancel}>
                Отмена
              </Button>
              <Button key="submit" type="primary" onClick={() => form.submit()}>
                Изменить
              </Button>
            </div>
          </div>,
        ]}
      >
        <Form<Client>
          form={form}
          onFinish={onFinish}
          initialValues={client || undefined}
        >
          <Form.Item name="name" required={true} label={"Имя клиента"}>
            <Input />
          </Form.Item>
          <Form.Item name="address" required={true} label={"Адрес клиента"}>
            <Input />
          </Form.Item>
          <Form.Item label={"Активен"} name="isActive" valuePropName="checked">
            <Checkbox />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default EditClientModal;
