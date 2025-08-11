import styled from "styled-components";
import {Select} from "antd";

export const MainDiv = styled.div`
    width: 100%;
    display: flex;
    flex-direction: row;
    gap: 32px;
    margin-bottom: 32px;
`

export const FilterUnitDiv = styled.div`
    display: flex;
    flex-direction: column;
`

export const StyledSelect = styled(Select)`
    margin-top: 8px;
    width: 100%;
`