export interface RoleType {
    id:number;
    name: string;
    guard_name?: string | null;
    is_system_role:number;
}