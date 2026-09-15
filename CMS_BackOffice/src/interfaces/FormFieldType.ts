export interface LocalizedString {
  en: string;
  my: string;
  ch: string;
}

export interface FormField {
  id: number;
  form_schema_id: number;
  field_key: string;
  field_type: string;
  field_section: string | null;
  sort_order: number;
  is_required: boolean;
  is_visible: boolean;
  is_searchable: boolean;
  
  // Localized Multi-lingual structures
  field_label: LocalizedString;
  field_placeholder: LocalizedString | null;
  field_hint: LocalizedString | null;

  validation_rules: Record<string, any> | string[] | null;
  field_options: string;
  conditional_logic: Record<string, any> | null;
  
  default_value: string | null;
  max_file_size_kb: number | null;
  allowed_extensions: string | string[] | null;
  
  created_at?: string;
  updated_at?: string;
}

export interface CreateFormFieldInput extends Omit<FormField, "id" | "created_at" | "updated_at"> {}
export interface UpdateFormFieldInput extends Partial<CreateFormFieldInput> {
  id: number;
}