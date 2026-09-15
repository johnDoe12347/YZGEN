export interface FormSubmissionStatusLogType {
  id: number;
  form_submission_id: number;
  from_status: string;
  to_status: string;
  internal_note: string | null;
  changed_by: number;
  changed_at: string;
  created_at?: string;
  updated_at?: string;
  deleted_at?: string | null;
  full_name:string;
  reference_no:string;
  changed_by_name:string;
}