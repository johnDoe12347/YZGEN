export type LocalizationString = {
  en?: string;
  my?: string;
  ch?: string;
};
export interface FormSubmissionAttachmentType {
  id: number;
  form_submission_id: number;
  form_title:LocalizationString;
  field_key: string;
  file_path: string;
  original_name: string;
  mime_type: string;
  file_size: number;
  is_verified: boolean;
  created_at?: string;
  updated_at?: string;
  full_name:string;
  reference_no:string;
}