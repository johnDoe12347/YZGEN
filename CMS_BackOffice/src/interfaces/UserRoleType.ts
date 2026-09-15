export interface UserRoleType {
  id: number;
  user_id: number;
  role_id: number;
  assigned_by?: number | null;

  created_at?: string;
  updated_at?: string;
}