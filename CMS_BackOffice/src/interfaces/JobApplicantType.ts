export interface JobApplicantType {
  id: number;
  applicant_name: string;
  applicant_email: string;
  contact_phone: string;
  subject: string;
  cover_letter: string;
  job_career_id: number;
  status: string;
  internal_notes?: string;
  attached_file_cv_url?: string;
  attached_file_project_url?: string;
  attached_file_other_url?: string;
}