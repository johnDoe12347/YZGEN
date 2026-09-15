<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Carbon\Carbon;

class SemesterStoreRequest extends FormRequest
{
    public function authorize(): bool
    {
        return auth()->user()?->can('create semesters') ?? false;
    }

    /**
     * Convert DD/MM/YYYY → Y-m-d before validation
     */
    protected function prepareForValidation(): void
    {
        $this->merge([
            'start_date' => $this->convertToYmd($this->start_date),
            'end_date'   => $this->convertToYmd($this->end_date),
        ]);
    }

    private function convertToYmd(?string $date): ?string
    {
        if (!$date) return null;

        try {
            return Carbon::createFromFormat('d/m/Y', $date)->format('Y-m-d');
        } catch (\Throwable $e) {
            return $date; // keep original so validation shows format error
        }
    }

    public function rules(): array
    {
        return [
            'semester_name' => 'required',
            'session_id'    => 'required|integer|gt:0',
            'start_date'    => 'required|date|before:end_date',
            'end_date'      => 'required|date|after:start_date',
        ];
    }

    public function messages(): array
    {
        return [
            'start_date.date' => 'Start date must be a valid date (DD/MM/YYYY).',
            'end_date.date'   => 'End date must be a valid date (DD/MM/YYYY).',
            'end_date.after_or_equal' => 'End date must be same or after start date.',
        ];
    }
}
