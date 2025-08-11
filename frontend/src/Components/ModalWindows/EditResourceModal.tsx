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
import {
  setActiveResources,
  setArchivedResources,
} from "../../Stores/Slices/ResourcesSlice.ts";
import {isAxiosError} from "axios";

interface Props {
  open: boolean;
  setOpen: (open: boolean) => void;
  setResourceNull: (resource: Resource | null) => void;
  resource: Resource | null;
  openArchived: boolean;
}

const EditClientModal = ({
  open,
  setOpen,
  setResourceNull,
  resource,
  openArchived,
}: Props) => {
  const dispatch = useDispatch();
  const [form] = Form.useForm<Resource>();

  const [api, contextHolder] = notification.useNotification();

  const editResourceCancel = () => {
    setResourceNull(null);
    setOpen(false);
  };

  useEffect(() => {
    if (resource) {
      form.setFieldsValue({
        name: resource.name,
        isActive: resource.isActive,
      });
    } else {
      form.resetFields();
    }
  }, [resource, form]);

  const onFinish: FormProps<Resource>["onFinish"] = async (values) => {
    try {
      const fullResource = {
        ...values,
        id: resource?.id,
      } as Resource;

      await BackendService.updateResource(fullResource);
      const resources = await BackendService.getResources(openArchived);
      if (openArchived) dispatch(setArchivedResources(resources));
      else dispatch(setActiveResources(resources));
      editResourceCancel();

      api.success({
        message: "Успех",
        description: `Ресурс успешно изменен`,
        icon: <CheckCircleOutlined style={{ color: "green" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    } catch (error) {
      console.error(error);

      api.error({
        message: "Ошибка",
        description: `Ресурс не может быть изменен`,
        icon: <CloseCircleOutlined style={{ color: "red" }} />,
        placement: "bottomRight",
        showProgress: true,
      });
    }
  };

  const handleDelete = async () => {
    try {
      await BackendService.deleteResource(resource!.id);
      const resources = await BackendService.getResources(false);
      dispatch(setActiveResources(resources));
      editResourceCancel();
      api.success({
        message: "Успех",
        description: `Ресурс успешно удален`,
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
          initialValues={resource || undefined}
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
