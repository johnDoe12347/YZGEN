import { apiClient } from "./apiClient";

const getAccountServicesData = async ( params) => {
  const response = await apiClient.get(`/page/menu_item_id/null`, {
    params,
  });
  return response.data;
};

export { getAccountServicesData };