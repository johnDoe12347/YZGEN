export interface BranchType {
  id: number;

  department_id: number;
  type: string;

  name_en: string;
  name_my: string;
  name_ch: string;

  address_en: string;
  address_my: string;
  address_ch: string;

  city_id: number;
  township_id: number;
  region_state_id: number;
  distinct_id: number;

  phone_numbers: string;

  latitude: string;
  longitude: string;

  opening_hours: string;

  status: string;

  created_at?: string;
  updated_at?: string;

  embed_map_src?: string;
  shared_map_url?:string;
}