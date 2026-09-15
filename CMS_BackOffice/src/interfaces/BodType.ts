export interface LocalizedString {
  en: string;
  my?: string | null;
  ch?: string | null;
}

export interface BodType {
  id: number;
  member_name: LocalizedString | null; 
  position: LocalizedString | null;
  member_messages : LocalizedString | null;
  profile_details : LocalizedString | null;
  profile_url?: string | File | null; 
  Joined_at?:string;
  category_id?: number | null;
  menu_id?: number | null;
  menu_item_id?: number | null;
  created_at?: string;
  updated_at?: string;
}