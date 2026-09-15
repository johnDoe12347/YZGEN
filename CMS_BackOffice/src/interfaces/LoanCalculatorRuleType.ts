export interface LoanCalculatorRuleType {
  id: number;
  rule_type: string;
  rules: string; 
  category_id?: number | null;
  menu_id?: number | null;
  menu_item_id?: number | null;
  is_show_on_home?: boolean | null;
  created_at?: string;
  updated_at?: string;

  category?: {
    id: number;
    name_en: string;
  };
  menu?: {
    id: number;
    name_en: string;
  };
  menu_item?: {
    id: number;
    title_en: string;
  };
}