import { Button, Spin, Table } from "antd";
import { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { BackendService } from "../../Backend/BackendService.ts";
import type { UnitOfMeasure } from "../../Models/UnitOfMeasure.ts";
import {
  setActiveUom,
  setArchivedUom,
} from "../../Stores/Slices/UnitsOfMeasureSlice.ts";
import type { ColumnsType } from "antd/es/table";
import EditUomModal from "../../Components/ModalWindows/EditUomModal.tsx";
import CreateUomModal from "../../Components/ModalWindows/CreateUomModal.tsx";
const UnitsOfMeasurePage = () => {
  const dispatch = useDispatch();

  const [openArchived, setOpenArchived] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [openCreateUomModal, setOpenCreateUomModal] = useState(false);
  const [openEditUomModal, setOpenEditUomModal] = useState(false);
  const [editedUom, setEditedUom] = useState<UnitOfMeasure | null>(null);

  const archivedUom = useSelector((state: RootState) => state.uom.archivedUom);
  const activeUom = useSelector((state: RootState) => state.uom.activeUom);

  useEffect(() => {
    const fetch = async () => {
      const uoms = await BackendService.getUnits(false);
      dispatch(setActiveUom(uoms));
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
  ] as ColumnsType<UnitOfMeasure>;

  const archivedOpenHandle = async () => {
    try {
      setIsLoading(true);
      const showArchived = !openArchived;
      const uoms = await BackendService.getUnits(showArchived);
      if (showArchived) {
        dispatch(setArchivedUom(uoms));
      } else {
        dispatch(setActiveUom(uoms));
      }
      setOpenArchived(showArchived);
    } catch (error) {
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleOnClick = (uom: UnitOfMeasure) => {
    setEditedUom(uom);
    setOpenEditUomModal(true);
  };

  return (
    <>
      <h1>Единицы измерения</h1>
      <div style={{ display: "flex", gap: 16, marginBottom: 32 }}>
        {openArchived ? undefined : (
          <Button type="primary" onClick={() => setOpenCreateUomModal(true)}>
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
      <EditUomModal
        open={openEditUomModal}
        setOpen={setOpenEditUomModal}
        setUomNull={setEditedUom}
        uom={editedUom}
        openArchived={openArchived}
      />
      <CreateUomModal
        open={openCreateUomModal}
        setOpen={setOpenCreateUomModal}
      />
      <Spin spinning={isLoading} size={"large"}>
        <Table<UnitOfMeasure>
          style={{ width: 200 }}
          columns={columns}
          bordered
          dataSource={openArchived ? archivedUom : activeUom}
          pagination={false}
          rowKey="id"
          onRow={(value) => ({ onClick: () => handleOnClick(value) })}
        ></Table>
      </Spin>
    </>
  );
};

export default UnitsOfMeasurePage;
