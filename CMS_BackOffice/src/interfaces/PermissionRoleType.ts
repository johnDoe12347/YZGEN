export interface PermissionRoleType {
  id: number;
  menu_id: number;
  role_id : number;
  enable_create : boolean;
  enable_update : boolean;
  enable_delete : boolean;
  enable_read   : boolean;
  created_at?: string;
  updated_at?: string;
}