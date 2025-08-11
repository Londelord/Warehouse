import { Button, Spin, Table } from "antd";
import { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { BackendService } from "../../Backend/BackendService.ts";
import {
  setActiveResources,
  setArchivedResources,
} from "../../Stores/Slices/ResourcesSlice.ts";
import EditResourceModal from "../../Components/ModalWindows/EditResourceModal.tsx";
import type { Resource } from "../../Models/Resource.ts";
import CreateResourceModal from "../../Components/ModalWindows/CreateResourceModal.tsx";
import type {ColumnsType} from "antd/es/table";

const ResourcesPage = () => {
  const dispatch = useDispatch();

  const [openArchived, setOpenArchived] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [openCreateResourceModal, setOpenCreateResourceModal] = useState(false);
  const [openEditResourceModal, setOpenEditResourceModal] = useState(false);
  const [editedResource, setEditedResource] = useState<Resource | null>(null);

  const archivedResources = useSelector(
    (state: RootState) => state.resources.archivedResources,
  );
  const activeResources = useSelector(
    (state: RootState) => state.resources.activeResources,
  );

  useEffect(() => {
    const fetch = async () => {
      const resources = await BackendService.getResources(false);
      dispatch(setActiveResources(resources));
    };

    try {
      setIsLoading(true);
      fetch();
    } catch (error) {
      console.log(error);
    } finally {
      setIsLoading(false);
    }
  }, []);

  const columns = [
    {
      title: "Наименование",
      dataIndex: "name",
      align: "center",
    },
  ] as ColumnsType<Resource>;

  const archivedOpenHandle = async () => {
    try {
      setIsLoading(true);
      const showArchived = !openArchived;
      const resources = await BackendService.getResources(showArchived);
      if (showArchived) {
        dispatch(setArchivedResources(resources));
      } else {
        dispatch(setActiveResources(resources));
      }
      setOpenArchived(showArchived);
    } catch (error) {
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleOnClick = (resource: Resource) => {
    setEditedResource(resource);
    setOpenEditResourceModal(true);
  };

  return (
    <>
      <h1>Ресурсы</h1>
      <div style={{ display: "flex", gap: 16, marginBottom: 32 }}>
        {openArchived ? undefined : (
          <Button
            type="primary"
            onClick={() => setOpenCreateResourceModal(true)}
          >
            Добавить
          </Button>
        )}
        <Button
          variant={openArchived ? "outlined" : "solid"}
          color={"purple"}
          onClick={archivedOpenHandle}
        >
          {openArchived ? "К рабочим" : "К архиву"}
        </Button>
      </div>
      <EditResourceModal
        open={openEditResourceModal}
        setOpen={setOpenEditResourceModal}
        setResourceNull={setEditedResource}
        resource={editedResource}
        openArchived={openArchived}
      />
      <CreateResourceModal
        open={openCreateResourceModal}
        setOpen={setOpenCreateResourceModal}
      />
      <Spin spinning={isLoading} size={"large"}>
        <Table<Resource>
          bordered
          style={{ width: 300 }}
          columns={columns}
          dataSource={openArchived ? archivedResources : activeResources}
          pagination={false}
          rowKey="id"
          onRow={(value) => ({ onClick: () => handleOnClick(value) })}
        ></Table>
      </Spin>
    </>
  );
};

export default ResourcesPage;
