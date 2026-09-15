export type LocalizationString = {
  en: string;
  my: string;
  ch: string;
};

export interface CategoryType {
  id: number;
  parent_id: number | null;
  name_en: string;
  name_my: string;
  name_ch: string;
  slug: string;
  sort_order: number;
  created_at?: string;
  updated_at?: string;
  short_description: LocalizationString;
  show_more_label: string;
}