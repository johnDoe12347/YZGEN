export interface FormSubmission {
  id: number;
  form_schema_id: number;
  user_id: number | null;
  reference_no: string;
  full_name: string;
  phone: string;
  email: string;
  nrc_number: string | null;
  date_of_birth: string;
  gender: string;
  dynamic_data: Record<string, any> | any[];
  status: string;
  ip_address: string | null;
  submitted_at: string;
  reviewed_by: number | null;
  created_at: string;
  updated_at: string;
  deleted_at: string | null;
  
  // Relations
  form_schema?: any;
  user?: any;
  reviewer?: any;
  form_submission_attachment?: any[];
}