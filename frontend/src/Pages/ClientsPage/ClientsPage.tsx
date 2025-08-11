import { Button, Spin, Table } from "antd";
import { ButtonsContainer } from "./ClientsPageStyles.ts";
import { useDispatch, useSelector } from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { useEffect, useState } from "react";
import { BackendService } from "../../Backend/BackendService.ts";
import {
  setActiveClients,
  setArchivedClients,
} from "../../Stores/Slices/ClientsSlice.ts";
import EditClientModal from "../../Components/ModalWindows/EditClientModal.tsx";
import type { Client } from "../../Models/Client.ts";
import CreateClientModal from "../../Components/ModalWindows/CreateClientModal.tsx";
import type { ColumnsType } from "antd/es/table";

const ClientsPage = () => {
  const dispatch = useDispatch();

  const activeClients = useSelector(
    (state: RootState) => state.clients.activeClients,
  );
  const archivedClients = useSelector(
    (state: RootState) => state.clients.archivedClients,
  );

  const [editedClient, setEditedClient] = useState<Client | null>(null);
  const [openClientEditModal, setOpenClientEditModal] = useState(false);
  const [openClientCreateModal, setOpenClientCreateModal] = useState(false);
  const [archivedOpen, setArchivedOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    const fetch = async () => {
      const clients = await BackendService.getClients(false);
      dispatch(setActiveClients(clients));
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
    {
      title: "Адрес",
      dataIndex: "address",
      align: "center",
    },
  ] as ColumnsType<Client>;

  const handleOnClick = (client: Client) => {
    setEditedClient(client);
    setOpenClientEditModal(true);
  };

  const archivedOpenHandle = async () => {
    try {
      setIsLoading(true);
      const showArchived = !archivedOpen;
      const clients = await BackendService.getClients(showArchived);

      if (showArchived) {
        dispatch(setArchivedClients(clients));
      } else {
        dispatch(setActiveClients(clients));
      }
      setArchivedOpen(showArchived);
    } catch (error) {
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <>
      <h1>Клиенты</h1>
      <ButtonsContainer>
        {archivedOpen ? undefined : (
          <Button
            type={"primary"}
            onClick={() => setOpenClientCreateModal(true)}
          >
            Добавить
          </Button>
        )}

        <Button
          variant={archivedOpen ? "outlined" : "solid"}
          color={"purple"}
          onClick={archivedOpenHandle}
        >
          {archivedOpen ? "К рабочим" : "К архиву"}
        </Button>
      </ButtonsContainer>
      <EditClientModal
        open={openClientEditModal}
        setOpen={setOpenClientEditModal}
        client={editedClient}
        setClientNull={setEditedClient}
        openArchived={archivedOpen}
      />
      <CreateClientModal
        open={openClientCreateModal}
        setOpen={setOpenClientCreateModal}
      />
      <Spin spinning={isLoading} size={"large"}>
        <Table<Client>
          bordered
          style={{ width: 400 }}
          columns={columns}
          dataSource={archivedOpen ? archivedClients : activeClients}
          pagination={false}
          rowKey={"id"}
          onRow={(value) => ({ onClick: () => handleOnClick(value) })}
        />
      </Spin>
    </>
  );
};

export default ClientsPage;
