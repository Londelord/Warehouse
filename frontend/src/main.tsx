import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "./index.css";
import MainNavbar from "./Components/MainNavbar/MainNavbar.tsx";
import { BrowserRouter, Navigate, Route, Routes } from "react-router";
import { ContentDiv, MainDiv } from "./mainStyles.ts";
import BalancesPage from "./Pages/BalancesPage/BalancesPage.tsx";
import ClientsPage from "./Pages/ClientsPage/ClientsPage.tsx";
import { Provider } from "react-redux";
import { store } from "./Stores/Store.ts";
import ResourcesPage from "./Pages/RecourcesPage/ResourcesPage.tsx";
import UnitsOfMeasurePage from "./Pages/UnitsOfMeasurePage/UnitsOfMeasurePage.tsx";
import ReceiptsPage from "./Pages/ReceiptsPage/ReceiptsPage.tsx";
import CreateReceiptPage from "./Pages/CreateReceiptPage/CreateReceiptPage.tsx";
import EditReceiptPage from "./Pages/EditReceiptPage/EditReceiptPage.tsx";
import ShipmentsPage from "./Pages/ShipmentsPage/ShipmentsPage.tsx";
import CreateShipmentPage from "./Pages/CreateShipmentPage/CreateShipmentPage.tsx";
import EditShipmentPage from "./Pages/EditShipmentPage/EditShipmentPage.tsx";
import ShipmentInfoPage from "./Pages/ShipmentInfoPage/ShipmentInfoPage.tsx";

createRoot(document.getElementById("root")!).render(
  <BrowserRouter>
    <StrictMode>
      <Provider store={store}>
        <MainDiv>
          <MainNavbar />
          <ContentDiv>
            <Routes>
              <Route path={"/"} element={<Navigate to={"/balances"} />} />
              <Route path={"/balances"} element={<BalancesPage />} />
              <Route path={"/clients"} element={<ClientsPage />} />
              <Route path={"/resources"} element={<ResourcesPage />} />
              <Route path={"/units"} element={<UnitsOfMeasurePage />} />
              <Route path={"receipts"} element={<ReceiptsPage />} />
              <Route
                path={"/receipts/create"}
                element={<CreateReceiptPage />}
              />
              <Route path={"/receipts/edit"} element={<EditReceiptPage />} />
              <Route path={"/shipments"} element={<ShipmentsPage />} />
              <Route
                path={"/shipments/create"}
                element={<CreateShipmentPage />}
              />
              <Route path={"/shipments/edit"} element={<EditShipmentPage />} />
              <Route
                path={"shipments/shipment-info"}
                element={<ShipmentInfoPage />}
              />
            </Routes>
          </ContentDiv>
        </MainDiv>
      </Provider>
    </StrictMode>
  </BrowserRouter>,
);
