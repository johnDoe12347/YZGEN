export interface DocumentType{
    id: number;
    department_id : number;
    category_id : number;
    menu_id?: number | null;
    menu_item_id?: number | null;
    title_en :string;
    title_my?: string | null;
    title_ch?: string | null;
    content_en? : string | null;
    content_my? : string | null;
    content_ch? : string | null;
    file_path?: string | null;
    featured_mobile_image?: string | File | null; 
    featured_desktop_image?: string | File | null; 
    status: string;
    posted_year?: string | null;
}