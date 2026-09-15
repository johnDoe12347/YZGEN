export interface InquiryType {
  id: number;
  contact_name: string;
  contact_email: string;
  phone: string;
  subject: string;
  message: string;
  department_id: number | null;
  status: string;
  internal_notes: string;
  ip_address: string;
  created_at?: string;
  updated_at?: string;
}