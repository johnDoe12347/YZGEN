<?php

namespace App\Helper;

use App\Models\Menu;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Route;

class PermissionHelper
{
    public static function getAccessLevel($routeName = null)
    {
        $routeName = $routeName ?? Route::currentRouteName();

        $menu = Menu::with('permissions')
            ->where('route_url', $routeName)
            ->first();

        if (!$menu || !Auth::check()) {
            return null;
        }

        $permission = $menu->permissions
            ->where('role_name', Auth::user()->role)
            ->first();

        return $permission->access_level ?? null;
    }

    public static function canRead($routeName = null)
    {
        $access = self::getAccessLevel($routeName);
        return in_array($access, ['R']);
    }

    public static function canWrite($routeName = null)
    {
        $access = self::getAccessLevel($routeName);
        return in_array($access, ['RW']);
    }

    public static function isDenied($routeName = null)
    {
        $access = self::getAccessLevel($routeName);
        return $access === 'D';
    }
}
