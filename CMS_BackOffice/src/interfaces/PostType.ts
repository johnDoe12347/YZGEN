export type LocalizationString = {
  en: string;
  my?: string;
  ch?: string;
};

export interface PostType {
  id: number;
  author_id: number;
  category_id: number;
  department_id: number;
  title_en: string;
  title_my: string;
  title_ch: string;
  slug: string;
  tag: string;
  menu_id: number;
  menu_item_id: number;
  content_en: string;
  content_my: string;
  content_ch: string;
  featured_mobile_image: string | null;
  featured_desktop_image: string | null;
  video_url: string | null;
  youtube_video_url?: string | null;
  is_enable_comment: boolean;
  status: string;
  is_public: boolean;
  is_show_on_home: boolean;
  categoryname?: string;
  departmentname?: string;
  sort_order: number;
  template_no: string;
  short_description: LocalizationString | null;
  is_replace_preview:boolean;
}