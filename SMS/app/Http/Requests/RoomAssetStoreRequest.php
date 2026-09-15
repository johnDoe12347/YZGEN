<?php
namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class RoomAssetStoreRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Adjust as needed for your auth logic
    }

    public function rules()
    {
        return [
            'asset_header_name' => 'required|string|max:255',
            'class_id' => 'nullable|integer|exists:school_classes,id',
            'section_id' => 'nullable|integer|exists:sections,id',
            'remarks' => 'nullable|string',

            'items' => 'required|array|min:1',
            'items.*.asset_id' => 'required|integer',
            'items.*.number_of_count' => 'required|integer|min:1',
            'items.*.asset_cost' => 'required|numeric|min:0',
            'items.*.purchased_date' => 'required|date_format:d/m/Y',
            'items.*.asset_status' => 'required|string',
            'items.*.remarks' => 'nullable|string',
            'items.*.attached_file_url' => [
                'nullable',
                'file',
                'mimes:pdf,doc,docx,xls,xlsx,jpg,jpeg,png',
                'max:10240',
            ],
        ];
    }
}
