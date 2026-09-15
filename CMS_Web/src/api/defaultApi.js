import { apiClient } from "./apiClient";

export const defaultApi = {
  // Fetches dynamic page content based on menu item and category IDs
  getPageDetails: async (menuItemId, categoryId, lng = "en") => {
    const response = await apiClient.get(
      `/page/menu_item_id/${menuItemId}/category_id/${categoryId}`,
      { params: { lng } },
    );
    return response.data;
  },
};
