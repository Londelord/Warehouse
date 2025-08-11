import styled from "styled-components";

export const MainNavbarDiv = styled.div`
    width: 13%;
    min-width: 200px;
    display: flex;
    flex-direction: column;
    background-image: linear-gradient(180deg, rgb(5, 39, 103) 0%, #3a0647 70%);
    color: white;
`;

export const StyledHeader = styled.div`
    background-color: rgba(0, 0, 0, 0.4);
    font-size: 18px;
    text-align: center;
`

export const NavigationContentDiv = styled.div`
    display: flex;
    flex-direction: column;
    justify-content: center;
    padding: 16px 16px 0 16px;
`

export const StyledNavigationButton = styled.button<{ $active: boolean }>`
    height: 50px;
    width: 100%;
    background-color: ${({$active}) => ($active ? "rgba(255,255,255,0.4)" : "transparent")};
    border: none;
    border-radius: 4px;
    text-align: left;
    padding: 0 16px;
    color: ${({$active}) => ($active ? "white" : "#DFDFDF")};;

    &:hover {
        background-color: rgba(255, 255, 255, 0.2);
        color: white;
    }
`;

export const StyledTitle = styled.div`
    font-size: 22px;
    font-weight: bold;
    padding-bottom: 8px;
`