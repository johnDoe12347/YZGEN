export interface CommentType {
  id: number;
  post_id: number;
  user_id?: number | null;
  guest_name?: string;
  guest_email?: string;
  content: string;
  status: "commented" | "approved" | "rejected";
  created_at?: string;
  updated_at?: string;
}