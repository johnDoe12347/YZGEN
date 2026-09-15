export interface MenuType {
  id: number;
  name_en: string;
  name_my: string;
  name_ch: string;
  slug: string;
  menu_route: string;
  icon_class_name: string | null;
  is_left_menu: boolean;
  status: "draft" | "published";
  sort_order: number;
  footer_sort_order: number;
  is_show_on_footer:boolean;
  template_no:string;
  created_at?: string;
  updated_at?: string;
}

export interface MenuFormInput {
  name_en: string;
  name_my: string;
  name_ch: string;
  slug: string;
  menu_route: string;

  icon_class_name: File | null; // ONLY FILE in form

  is_left_menu: "0" | "1"; // UI control
  status: "draft" | "published";
  sort_order: number;
  template_no: string;
  footer_sort_order: number;
  is_show_on_footer:boolean;
}