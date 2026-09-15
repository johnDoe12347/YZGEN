<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class PageUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $id = $this->route('id');
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;

        return [
            'parent_id'     => 'sometimes|nullable|integer|exists:pages,id',
            'menu_id'       => 'sometimes|nullable|integer|exists:menus,id',
            'menu_item_id'  => 'sometimes|nullable|integer|exists:menu_items,id',
            'title_en'      => 'sometimes|string',
            'title_my'      => 'sometimes|nullable|string',
            'title_ch'      => 'sometimes|nullable|string',
            'slug'          => 'sometimes|required|string|max:50',
            'bg_color'      => 'nullable|string',
            'content_en'    => 'sometimes|nullable|string',
            'content_my'    => 'sometimes|nullable|string',
            'content_ch'    => 'sometimes|nullable|string',
            'status'        => 'sometimes|string',
            'route_url'     => 'sometimes|nullable|string|max:255',
            'is_show_on_home' => 'sometimes|nullable|boolean',
            'featured_mobile_image_left'  => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_mobile_image_right' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_desktop_image_left' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'featured_desktop_image_right'=> 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'video_url'         => 'sometimes|nullable|file|mimes:mp4,webm,ogg|max:' . $maxSizeKb,
            'youtube_video_url' => 'sometimes|nullable|string',  
            'category_id'       => 'sometimes|nullable|integer|exists:categories,id',
            'short_description_en' => 'sometimes|nullable|string',
            'short_description_my' => 'sometimes|nullable|string',
            'short_description_ch' => 'sometimes|nullable|string',
            'template_no' => 'sometimes|required|integer|min:0',
            'sort_order' => 'sometimes|required|numeric',
            'is_replace_preview'=> 'sometimes|required|boolean'
             // we rmove unique cause frontend integration 8/07/2026
            // 'sort_order' => [
            //     'sometimes',
            //     'required',
            //     'numeric',
            //     Rule::unique('pages', 'sort_order')
            //         ->ignore($this->route('id'))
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