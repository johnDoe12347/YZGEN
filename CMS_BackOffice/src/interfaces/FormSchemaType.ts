export type LocalizationString = {
  en: string;
  my: string;
  ch: string;
};

export interface FormSchemaType {
  id: number;
  product_type: string;
  version: string;
  is_required_login: boolean;
  form_title: LocalizationString;
  form_description: LocalizationString;
  success_msg: LocalizationString;
  category_id?: number;
  page_id?: number;
  created_at?: string;
  updated_at?: string;
}