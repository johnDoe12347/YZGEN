export interface LocalizedString {
  en: string;
  my?: string | null;
  ch?: string | null;
}

export interface FaqType {
  id: number;
  question: LocalizedString | null; 
  answer: LocalizedString | null;
  reference_url?: string | null;
  category_id : number;
  menu_id?: number | null;
  menu_item_id?: number | null;
  created_at?: string;
  updated_at?: string;
}