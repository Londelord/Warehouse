import {
  Button,
  Checkbox,
  Form,
  type FormProps,
  Input,
  Modal,
  notification,
} from "antd";
import { useEffect } from "react";
import { BackendService } from "../../Backend/BackendService.ts";
import { useDispatch } from "react-redux";
import { CheckCircleOutlined, CloseCircleOutlined } from "@ant-design/icons";
import type { Resource } from "../../Models/Resource.ts";
import type { UnitOfMeasure } from "../../Models/UnitOfMeasure.ts";
import {
  setActiveUom,
  setArchivedUom,
} from "../../Stores/Slices/UnitsOfMeasureSlice.ts";
import { isAxiosError } from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
  setUomNull: (uom: UnitOfMeasure | null) => void;
  uom: UnitOfMeasure | null;
  openArchived: boolean;
}

const EditClientModal = ({
  open,
  setOpen,
  setUomNull,
  uom,
  openArchived,
}: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<UnitOfMeasure>();

  const [api, contextHolder] = notification.useNotification();

  const editResourceCancel = () => {
    setUomNull(null);
    setOpen(false);
  };

  useEffect(() => {
    if (uom) {
      form.setFieldsValue({
        name: uom.name,
        isActive: uom.isActive,
      });
    } else {
      form.resetFields();
    }
  }, [uom, form]);

  const onFinish: FormProps<UnitOfMeasure>["onFinish"] = async (values) => {
    try {
      const fullUom = {
        ...values,
        id: uom?.id,
      } as UnitOfMeasure;

      await BackendService.updateUnit(fullUom);
      const units = await BackendService.getUnits(openArchived);
      if (openArchived) dispatch(setArchivedUom(units));
      else dispatch(setActiveUom(units));
      editResourceCancel();

      api.success({
        message: "Успех",
        description: `Единица измерения успешно изменена`,
        icon: <CheckCircleOutlined style={{ color: "green" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    } catch (error) {
      console.error(error);

      api.error({
        message: "Ошибка",
        description: "Ошибка при изменении единицы измерения",
        icon: <CloseCircleOutlined style={{ color: "red" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    }
  };

  const handleDelete = async () => {
    try {
      await BackendService.deleteUnit(uom!.id);
      const units = await BackendService.getUnits(false);
      dispatch(setActiveUom(units));
      editResourceCancel();
      api.success({
        message: "Успех",
        description: `Единица измерения успешно удалена`,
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
        title={"Изменить ресурс"}
        onCancel={editResourceCancel}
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
              <Button key="cancel" onClick={editResourceCancel}>
                Отмена
              </Button>
              <Button key="submit" type="primary" onClick={() => form.submit()}>
                Изменить
              </Button>
            </div>
          </div>,
        ]}
      >
        <Form<Resource>
          form={form}
          onFinish={onFinish}
          initialValues={uom || undefined}
        >
          <Form.Item name="name" required={true} label={"Название"}>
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
