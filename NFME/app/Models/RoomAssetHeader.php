<?php
namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

class RoomAssetHeader extends Model
{
     protected $table = 'room_asset_header';
    protected $fillable = [
        'asset_header_name',
        'class_id',
        'section_id',
        'remarks'
    ];

    public function class(): BelongsTo
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function section(): BelongsTo
    {
        return $this->belongsTo(Section::class, 'section_id');
    }

    public function items(): HasMany
    {
        return $this->hasMany(RoomAssetItem::class, 'room_asset_header_id');
    }
}