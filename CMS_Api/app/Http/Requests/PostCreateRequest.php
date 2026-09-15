<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class PostCreateRequest extends FormRequest
{
    public function authorize()
    {
        return true;
    }

    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'category_id' => 'required|exists:categories,id',
            'department_id' => 'required|exists:departments,id',
            'title_en' => 'required|string|max:255',
            'title_my' => 'nullable|string|max:255',
            'title_ch' => 'nullable|string|max:255',
            'slug' => 'required|string|max:50',
            'tag' => 'nullable|string|max:255',
            'content_en' => 'nullable|string',
            'content_my' => 'nullable|string',
            'content_ch' => 'nullable|string',
            'featured_mobile_image' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'featured_desktop_image' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'video_url' => 'nullable|file|mimes:mp4,webm,ogg|max:' . $maxSizeKb,
            'youtube_video_url' => 'nullable|string',
            'status' => 'required|string',
            'is_public' => 'required|boolean',
            'menu_id' => 'nullable|exists:menus,id',
            'menu_item_id' => 'nullable|exists:menu_items,id',
            'is_show_on_home' => 'nullable|boolean',
            'is_enable_comment' => 'nullable|boolean',
            'template_no' => 'required|integer|min:0',
            'sort_order' => 'required|numeric',
             // we rmove unique cause frontend integration 8/07/2026
            // 'sort_order' => [
            //     'required',
            //     'numeric',
            //     Rule::unique('posts', 'sort_order')
            //         ->where(fn ($query) => $query->where('is_delete', 0)),
            // ],
            'short_description' =>'required|array',
            'short_description.en' => 'nullable|string',
            'short_description.my' => 'nullable|string',
            'short_description.ch' => 'nullable|string',
            'is_replace_preview'=> 'required|boolean'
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