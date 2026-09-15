<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;

class FormSchemaModel extends BaseModel
{
    use HasFactory,SoftDeletes;

    protected $table = 'form_schemas';

    protected $fillable = [
        'product_type',
        'version',
        'is_required_login',
        'form_title',
        'form_description',
        'category_id',
        'success_msg',
        'page_id'
    ];

    protected $casts = [
        'is_required_login' => 'boolean',
        'form_title' => 'array',
        'form_description' => 'array',
        'success_msg' => 'array',
    ];

    public function fields()
    {
        return $this->hasMany(FormFieldModel::class, 'form_schema_id','id');
    }

    public function formSubmission()
    {
        return $this->hasMany(FormSubmissionModel::class, 'form_schema_id','id');
    }

    public function page()
    {
        return $this->belongsTo(PageModel::class, 'page_id', 'id');
    }

    public function category()
    {
        return $this->belongsTo(CategoryModel::class, 'category_id', 'id');
    }
}