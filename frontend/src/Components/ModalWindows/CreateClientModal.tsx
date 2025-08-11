import { useDispatch } from "react-redux";
import { Button, Form, type FormProps, Input, Modal } from "antd";
import { BackendService } from "../../Backend/BackendService.ts";
import { setActiveClients } from "../../Stores/Slices/ClientsSlice.ts";
import type { CreateClientRequest } from "../../Backend/Contracts.ts";
import useNotification from "antd/es/notification/useNotification";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import { isAxiosError } from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
}

const CreateClientModal = ({ open, setOpen }: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<CreateClientRequest>();

  const [api, contextHolder] = useNotification();

  const createClientCancel = () => {
    form.resetFields();
    setOpen(false);
  };

  const onFinish: FormProps<CreateClientRequest>["onFinish"] = async (
    request,
  ) => {
    try {
      await BackendService.createClient(request);
      form.resetFields();
      const clients = await BackendService.getClients(false);
      dispatch(setActiveClients(clients));
      createClientCancel();
      api.success({
        message: "Успешно добавлено",
        description: `Клиент "${request.name}" успешно добавлен`,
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
        title={"Добавить пользователя"}
        onCancel={createClientCancel}
        footer={[
          <Button key={"cancel"} onClick={createClientCancel}>
            Отмена
          </Button>,
          <Button key={"submit"} type={"primary"} onClick={() => form.submit()}>
            Добавить
          </Button>,
        ]}
      >
        <Form<CreateClientRequest> form={form} onFinish={onFinish}>
          <Form.Item name="name" required={true} label={"Имя клиента"}>
            <Input />
          </Form.Item>
          <Form.Item name="address" required={true} label={"Адрес клиента"}>
            <Input />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default CreateClientModal;
