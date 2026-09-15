<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class PageCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'parent_id'=>'nullable|integer|exists:pages,id',
            'menu_id'=>'nullable|integer|exists:menus,id',
            'menu_item_id'=>'nullable|integer|exists:menu_items,id',
            'title_en'=>'required|string',
            'title_my'=>'nullable|string',
            'title_ch'=>'nullable|string',
            'bg_color'=>'nullable|string',
            'slug'=>'required|string|max:50',
            'content_en'=>'nullable|string',
            'content_my'=>'nullable|string',
            'content_ch'=>'nullable|string',
            'status'=>'nullable|string',
            'route_url'=>'nullable|string|max:255',
            'is_show_on_home'=>'nullable|boolean',
            'featured_mobile_image_left'=>'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_mobile_image_right'=>'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_desktop_image_left'=>'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_desktop_image_right'=>'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'video_url'=>'nullable|file|mimes:mp4,webm,ogg|max:' . $maxSizeKb,
            'youtube_video_url'=>'nullable|string',        
            'category_id'=>'nullable|integer|exists:categories,id',       
            'short_description_en'=>'nullable|string',
            'short_description_my'=>'nullable|string',
            'short_description_ch'=>'nullable|string',
            'template_no'=>'required|integer|min:0',
            'sort_order'=>'required|numeric',
            'is_replace_preview'=>'required|boolean'
             // we rmove unique cause frontend integration 8/07/2026
            // 'sort_order' => [
            //     'required',
            //     'numeric',
            //     Rule::unique('pages', 'sort_order')
            //         ->where(fn ($query) => $query->where('is_delete', 0)),
            // ],
        ];
    }

    protected function failedValidation(Validator $validator)
    {
        throw new HttpResponseException(response()->json([
            'success' => false,
            'message' => $validator->errors()
        ], 422));
    }
}