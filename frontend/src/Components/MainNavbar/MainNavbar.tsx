import {
  MainNavbarDiv,
  NavigationContentDiv,
  StyledHeader,
  StyledNavigationButton,
  StyledTitle
} from "./MainNavbarStyles.ts";
import {useLocation, useNavigate} from "react-router";

const MainNavbar = () => {
  const navigate = useNavigate();
  const location = useLocation();
  return (
    <MainNavbarDiv>
      <StyledHeader onClick={() => navigate("/")}>
        <p>Управление складом</p>
      </StyledHeader>
      <NavigationContentDiv>
        <StyledTitle>Склад</StyledTitle>
        <StyledNavigationButton $active={location.pathname === "/balances"}
                                onClick={() => navigate("/balances")}>Баланс</StyledNavigationButton>
        <StyledNavigationButton $active={location.pathname === "/receipts"}
                                onClick={() => navigate("/receipts")}>Поступления</StyledNavigationButton>
        <StyledNavigationButton $active={location.pathname === "/shipments"}
                                onClick={() => navigate("/shipments")}>Отгрузки</StyledNavigationButton>
        <StyledTitle>Справочники</StyledTitle>
        <StyledNavigationButton $active={location.pathname === "/clients"}
                                onClick={() => navigate("/clients")}>Клиенты</StyledNavigationButton>
        <StyledNavigationButton $active={location.pathname === "/units"}
                                onClick={() => navigate("/units")}>Единицы измерения</StyledNavigationButton>
        <StyledNavigationButton $active={location.pathname === "/resources"}
                                onClick={() => navigate("/resources")}>Ресурсы</StyledNavigationButton>
      </NavigationContentDiv>
    </MainNavbarDiv>
  );
};

export default MainNavbar;