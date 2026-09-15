<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BannerUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        $id = $this->route('id');
        return [
            'title_en' => 'sometimes|string',
            'title_my' => 'sometimes|nullable|string',
            'title_ch' => 'sometimes|nullable|string',

            'image_desktop_url_en' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_desktop_url_my' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_desktop_url_ch' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_mobile_url_en'  => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_mobile_url_my'  => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_mobile_url_ch'  => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,

            'image_desktop_size' => 'sometimes|nullable|string',
            'image_mobile_size' => 'sometimes|nullable|string',

            'page_id' => 'sometimes|integer|exists:pages,id',

            'sort_order' => [
                'sometimes',
                'required',
                'numeric',
                Rule::unique('banners', 'sort_order')
                ->ignore($this->route('id')) 
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],
                  

            'content_en' => 'sometimes|required|string',
            'content_my' => 'sometimes|nullable|string',
            'content_ch' => 'sometimes|nullable|string',

            'status' => 'sometimes|string',
            'is_show_on_home' => 'sometimes|nullable|boolean',
            'link_uri' => 'sometimes|nullable|string',
            'short_description_en' => 'sometimes|required|string',
            'short_description_my' => 'sometimes|nullable|string',
            'short_description_ch' => 'sometimes|nullable|string',
            'template_no' => 'sometimes|required|integer|min:0',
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