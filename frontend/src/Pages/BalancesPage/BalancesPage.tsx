import { Spin, Table } from "antd";
import BalancesFilterBar from "../../Components/BalancesFilterBar/BalancesFilterBar.tsx";
import { useEffect, useState } from "react";
import type { Balance } from "../../Models/Balance.ts";
import {useDispatch, useSelector} from "react-redux";
import type { RootState } from "../../Stores/Store.ts";
import { BackendService } from "../../Backend/BackendService.ts";
import {setBalances} from "../../Stores/Slices/BalancesSlice.ts";

const BalancesPage = () => {
  const dispatch = useDispatch();

  const [isLoading, setIsLoading] = useState(false);
  const balances = useSelector((state: RootState) => state.balances.balances);

  const unarchivedResource = useSelector(
    (state: RootState) => state.filters.unarchivedResources,
  );
  const unarchivedUoms = useSelector(
    (state: RootState) => state.filters.unarchivedUoms,
  );

  useEffect(() => {
    const fetch = async () => {
      const balances = await BackendService.getBalances([], []);
      dispatch(setBalances(balances));
    };

    try {
      setIsLoading(true);
      fetch();
    } catch (e) {
      console.error(e);
    } finally {
      setIsLoading(false);
    }
  }, [dispatch, unarchivedResource, unarchivedUoms]);

  const columns = [
    {
      title: "Ресурс",
      dataIndex: "resourceName",
    },
    {
      title: "Единица измерения",
      dataIndex: "unitOfMeasureName",
    },
    {
      title: "Количество",
      dataIndex: "quantity",
    },
  ];

  return (
    <>
      <h1>Баланс</h1>
      <BalancesFilterBar />
      {isLoading ? (
        <Spin tip={"loading..."}></Spin>
      ) : (
        <Table<Balance>
          dataSource={balances}
          rowKey={"id"}
          columns={columns}
          pagination={false}
        ></Table>
      )}
    </>
  );
};

export default BalancesPage;
