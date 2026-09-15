export interface LocalizedString {
  en: string;
  my?: string | null;
  ch?: string | null;
}

export interface BenefitType {
  id: number;
  title: LocalizedString | null; 
  description: LocalizedString | null;
  
  icon_path_url?: string | File | null; 
  created_at?: string;
  updated_at?: string;
}