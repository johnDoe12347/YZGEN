<?php
// app/Models/RoomAssetItem.php
namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class RoomAssetItem extends Model
{
    protected $fillable = [
        'room_asset_header_id',
        'asset_id',
        'number_of_count',
        'asset_cost',
        'purchased_date',
        'asset_status',
        'remarks',
        'attached_file_url',
    ];

    public function header(): BelongsTo
    {
        return $this->belongsTo(RoomAssetHeader::class, 'room_asset_header_id');
    }
    public function asset()
{
    return $this->belongsTo(SchoolAsset::class, 'asset_id');
}

protected $casts = [
    'purchased_date' => 'date',
];

}
