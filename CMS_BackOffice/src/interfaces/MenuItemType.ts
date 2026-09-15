export interface MenuItemType {
  id: number;
  menu_id: number;
  parent_id?: number | null;
  title_en: string;
  title_my: string;
  title_ch: string;
  menu_item_group_en?: string;
  menu_item_group_my?: string;
  menu_item_group_ch?: string;
  route_url: string;
  icon_class_name: File | string | null;
  sort_order: number;
  template_no: string;
  status: "draft" | "published";
  is_show_on_home: boolean;
  created_at?: string;
  updated_at?: string;
  footer_sort_order: number;
  is_show_on_footer:boolean;
}