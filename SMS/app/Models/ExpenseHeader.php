<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

class ExpenseHeader extends Model
{
    use HasFactory;

    protected $table = 'expense_headers';

    protected $fillable = [
        'expense_header_name',
        'expense_header_description',
        'expensed_at',
        'notes',
        'created_by',
        'updated_by',
    ];

    protected $casts = [
        'expensed_at' => 'datetime',
        'created_at' => 'datetime',
        'updated_at' => 'datetime',
    ];

    public function expenseItems(): HasMany
    {
        return $this->hasMany(ExpenseItem::class, 'expense_header_id');
    }

    public function createdBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'created_by');
    }

    public function updatedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'updated_by');
    }
}