<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class PostUpdateRequest extends FormRequest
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
            'category_id' => 'sometimes|exists:categories,id',
            'department_id' => 'sometimes|exists:departments,id',
            'title_en' => 'sometimes|required|string|max:255',
            'title_my' => 'sometimes|nullable|string|max:255',
            'title_ch' => 'sometimes|nullable|string|max:255',
            'slug' => 'sometimes|required|string|max:50',
            'tag' => 'sometimes|nullable|string|max:255',
            'content_en' => 'sometimes|nullable|string',
            'content_my' => 'sometimes|nullable|string',
            'content_ch' => 'sometimes|nullable|string',
            'featured_mobile_image' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'featured_desktop_image' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'video_url' => 'sometimes|nullable|file|mimes:mp4,webm,ogg|max:' . $maxSizeKb,
            'youtube_video_url' => 'sometimes|nullable|string',
            'status' => 'sometimes|string',
            'is_public' => 'sometimes|boolean',
            'menu_id' => 'sometimes|nullable|exists:menus,id',
            'menu_item_id' => 'sometimes|nullable|exists:menu_items,id',
            'is_show_on_home' => 'sometimes|nullable|boolean',
            'is_enable_comment' => 'sometimes|nullable|boolean',
            'template_no' => 'sometimes|required|integer|min:0',
            'sort_order' => 'sometimes|required|numeric',
            // we rmove unique cause frontend integration 8/07/2026
            // 'sort_order' => [
            //     'sometimes',
            //     'required',
            //     'numeric',
            //     Rule::unique('posts', 'sort_order')
            //         ->ignore($this->route('id'))
            //         ->where(fn ($query) => $query->where('is_delete', 0)),
            // ],
            'short_description' =>'sometimes|required|array',
            'short_description.en' => 'sometimes|nullable|string',
            'short_description.my' => 'sometimes|nullable|string',
            'short_description.ch' => 'sometimes|nullable|string',
            'show_more_label' => 'sometimes|nullable|string',
            'is_replace_preview'=> 'sometimes|required|boolean'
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