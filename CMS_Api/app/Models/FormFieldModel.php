<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;

class FormFieldModel extends BaseModel
{
    use HasFactory,SoftDeletes;

    protected $table = 'form_fields';

    protected $fillable = [
        'form_schema_id',
        'field_key',
        'field_type',
        'field_section',
        'sort_order',
        'is_required',
        'is_visible',
        'is_searchable',
        'field_label',
        'field_placeholder',
        'field_hint',
        'validation_rules',
        'field_options',
        'conditional_logic',
        'default_value',
        'max_file_size_kb',
        'allowed_extensions'
    ];

    protected $casts = [
        'field_label' => 'array',
        'field_placeholder' => 'array',
        'field_hint' => 'array',
        'validation_rules' => 'array',
        'field_options' => 'array',
        'conditional_logic' => 'array',
        'allowed_extensions' => 'array'
    ];

    /**
     * Relation: FormField belongs to FormSchema
     */
    public function formSchema()
    {
        return $this->belongsTo(FormSchemaModel::class, 'form_schema_id', 'id');
    }
}