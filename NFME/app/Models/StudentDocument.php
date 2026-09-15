<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class StudentDocument extends Model
{
    use HasFactory;
    protected $fillable = [
        'student_id',
        'document_name',
        'mime_type',
        'file_path',
        'file_size',
        'uploaded_by',
        'session_id',
        'inactive'
    ];

}
