import { useDispatch } from "react-redux";
import { Button, Form, type FormProps, Input, Modal } from "antd";
import { BackendService } from "../../Backend/BackendService.ts";
import type { CreateResourceRequest } from "../../Backend/Contracts.ts";
import useNotification from "antd/es/notification/useNotification";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import { setActiveResources } from "../../Stores/Slices/ResourcesSlice.ts";
import { isAxiosError } from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
}

const CreateResourceModal = ({ open, setOpen }: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<CreateResourceRequest>();

  const [api, contextHolder] = useNotification();

  const createResourceCancel = () => {
    form.resetFields();
    setOpen(false);
  };

  const onFinish: FormProps<CreateResourceRequest>["onFinish"] = async (
    request,
  ) => {
    try {
      await BackendService.createResource(request);
      form.resetFields();
      const resources = await BackendService.getResources(false);
      dispatch(setActiveResources(resources));
      createResourceCancel();
      api.success({
        message: "Успешно добавлено",
        description: `Ресурс "${request.name}" успешно создан`,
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
        title={"Создать ресурс"}
        onCancel={createResourceCancel}
        footer={[
          <Button key={"cancel"} onClick={createResourceCancel}>
            Отмена
          </Button>,
          <Button key={"submit"} type={"primary"} onClick={() => form.submit()}>
            Добавить
          </Button>,
        ]}
      >
        <Form<CreateResourceRequest> form={form} onFinish={onFinish}>
          <Form.Item name="name" required={true} label={"Наименование ресурса"}>
            <Input />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default CreateResourceModal;
