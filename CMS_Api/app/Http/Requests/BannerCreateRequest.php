<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BannerCreateRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'title_en' => 'required|string',
            'title_my' => 'nullable|string',
            'title_ch' => 'nullable|string',
            'image_desktop_url_en' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'image_mobile_url_en' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_desktop_url_my' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_mobile_url_my' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_desktop_url_ch' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_mobile_url_ch' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,
            'image_desktop_size' => 'nullable|integer',
            'image_mobile_size' => 'nullable|integer',
            'page_id' => 'required|integer|exists:pages,id',
            'sort_order' => [
                'required',
                'numeric',
                Rule::unique('banners', 'sort_order')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],
            'content_en' => 'required|string',
            'content_my' => 'nullable|string',
            'content_ch' => 'nullable|string',
            'status' => 'required|string',
            'is_show_on_home' => 'nullable|boolean',
            'link_uri' => 'nullable|string',
            'short_description_en' => 'required|string',
            'short_description_my' => 'nullable|string',
            'short_description_ch' => 'nullable|string',
            'template_no' => 'required|integer|min:0',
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