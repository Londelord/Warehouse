import styled from "styled-components";

export const StyledSpan = styled.span<{ status: number }>`
  background-color: ${({ status }) => (status === 0 ? "#717171" : "#00bf1b")};
    color: white;
    border-radius: 5px;
    padding: 4px;
`;
