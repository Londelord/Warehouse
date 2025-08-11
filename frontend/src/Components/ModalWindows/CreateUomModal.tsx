import { useDispatch } from "react-redux";
import { Button, Form, type FormProps, Input, Modal } from "antd";
import { BackendService } from "../../Backend/BackendService.ts";
import type { CreateUomRequest } from "../../Backend/Contracts.ts";
import useNotification from "antd/es/notification/useNotification";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import { setActiveUom } from "../../Stores/Slices/UnitsOfMeasureSlice.ts";
import { isAxiosError } from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
}

const CreateResourceModal = ({ open, setOpen }: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<CreateUomRequest>();

  const [api, contextHolder] = useNotification();

  const createUomCancel = () => {
    form.resetFields();
    setOpen(false);
  };

  const onFinish: FormProps<CreateUomRequest>["onFinish"] = async (request) => {
    try {
      await BackendService.createUom(request);
      form.resetFields();
      const units = await BackendService.getUnits(false);
      dispatch(setActiveUom(units));
      createUomCancel();
      api.success({
        message: "Успешно добавлено",
        description: `Единица измерения "${request.name}" успешно создана`,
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
        title={"Создать единицу измерения"}
        onCancel={createUomCancel}
        footer={[
          <Button key={"cancel"} onClick={createUomCancel}>
            Отмена
          </Button>,
          <Button key={"submit"} type={"primary"} onClick={() => form.submit()}>
            Добавить
          </Button>,
        ]}
      >
        <Form<CreateUomRequest> form={form} onFinish={onFinish}>
          <Form.Item
            name="name"
            required={true}
            label={"Наименование единицы измерения"}
          >
            <Input />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
};

export default CreateResourceModal;
