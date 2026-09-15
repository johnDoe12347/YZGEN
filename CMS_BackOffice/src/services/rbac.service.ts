export const transformRBACMenu = (data: any[]) => {
  const grouped: Record<string, any> = {};

  (data || []).forEach((item) => {
    const group = item.menu_group || "Others";

    if (!grouped[group]) {
      grouped[group] = {
        name: group,
        items: [],
      };
    }

    grouped[group].items.push({
      label: item.menu_label,
      path: item.menu_path,
      permissions: {
        create: item.enable_create === 1,
        read: item.enable_read === 1,
        update: item.enable_update === 1,
        delete: item.enable_delete === 1,
      },
    });
  });

  return Object.values(grouped);
};
