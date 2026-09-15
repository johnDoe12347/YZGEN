<?php
namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class MenuPermission extends Model
{
    protected $fillable = [
        'menu_id',
        'access_level',
        'role_name'
    ];

    public function menu()
    {
        return $this->belongsTo(Menu::class);
    }
}
