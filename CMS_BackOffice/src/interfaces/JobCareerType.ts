export interface JobCareerType {
  id?: number; 
  category_id?: number | null;
  menu_id?: number | null;
  menu_item_id?: number | null;
  job_title_en: string;
  job_title_my?: string | null;
  job_description_en: string;
  job_description_my?: string | null;
  job_requirement_en: string;
  job_requirement_my?: string | null;
  job_type: "FullTime" | "PartTime";
  department_id?: number | null;
  branch_id?: number | null;
  status: "open" | "new" | "announcement" | "closed" | string;
  salary_status_en?: string | null;
  salary_status_my?: string | null;
  valid_from: string; 
  valid_to: string;
  created_at?: string;
  updated_at?: string;
  job_position?: string | null;
  required_skills_en?: string | null;
  required_skills_my?: string | null;
  benefit_ids?: number[] | null;
}