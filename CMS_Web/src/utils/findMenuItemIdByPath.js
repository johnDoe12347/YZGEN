/**
 * Recursively scans the menu tree from the API to find an item matching the browser path
 */
export const findMenuItemIdByPath = (menuData, currentPath) => {
  if (!Array.isArray(menuData)) return null;

  for (const menu of menuData) {
    // Check top-level routes (e.g., /home, /corporate)
    if (menu.menu_route === currentPath) {
      return menu.id || menu.menu_item_id;
    }

    // Check child routes (e.g., /personal/current-account)
    if (menu.menu_items && Array.isArray(menu.menu_items)) {
      const matchedChild = menu.menu_items.find(
        (item) =>
          item.route_url === currentPath || `/${item.slug}` === currentPath,
      );
      if (matchedChild) {
        return matchedChild.id || matchedChild.menu_item_id;
      }
    }
  }
  return null;
};
