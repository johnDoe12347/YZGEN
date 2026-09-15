import { apiClient } from "./apiClient";

export const pageApi = {
  /**
   * Fetches specific page details based on a menu item ID
   */
  getPageByMenuItemId: async (menuItemId, params) => {
    const response = await apiClient.get(`/page/menu_item_id/${menuItemId}`, {
      params,
    });
    return response.data;
  },
  getPreviewPageByMenuItemId: async (menuItemId, { lng }) => {
    const response = await apiClient.get(
      `/page/menu_item_id/${menuItemId}/published_preview`,
      { params: { lng } },
    );
    return response.data;
  },
};
