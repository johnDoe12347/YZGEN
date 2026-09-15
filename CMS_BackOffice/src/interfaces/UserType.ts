export interface UserType {
  id: number;
  name: string;
  department_id?: number;
  email: string;
  password?: string;
  profile_path?: string;
  is_remember_me?: number;
  signin_attempts?: number;
  otp?: string;
  expired_at?: string;
  created_at?: string;
  updated_at?: string;
  is_system_user:number;
  user_role:string;
}