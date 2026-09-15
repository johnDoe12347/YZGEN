<?php
namespace App\Http\Controllers;

use Illuminate\Routing\Controller as BaseController;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Request;

class RBACController extends BaseController
{
    protected function authorizeAccess(string $action)
    {
        $allowedActions = ['enable_create', 'enable_read', 'enable_update', 'enable_delete'];
        if (!in_array($action, $allowedActions, true)) {
            abort(500, "Invalid RBAC action: {$action}");
        }

        $user = Auth::user();
        if (!$user) {
            abort(401, 'Unauthorized');
        }

        $role = DB::table('user_roles')
            ->where('user_id', $user->id)
            ->where('is_delete', 0)
            ->first();
        if (!$role) {
            abort(403, 'No role assigned');
        }

        $currentPath = $this->resolveCurrentMenuPath();
        $menu = $this->resolveMenuFromPath($currentPath);

        if (!$menu) {
            Log::error('RBAC menu not found for path', [
                'path' => $currentPath,
                'user_id' => $user->id,
            ]);
            abort(403, 'Menu not found');
        }

        $cacheKey = "rbac_{$role->role_id}_{$menu->id}_{$action}";
        $hasPermission = Cache::remember($cacheKey, 300, function () use ($role, $menu, $action) {
            return DB::table('permission_roles')
                ->where('role_id', $role->role_id)
                ->where('menu_id', $menu->id)
                ->where('is_delete', 0)
                ->where($action, 1)
                ->exists();
        });

        if (!$hasPermission) {
            Log::warning('RBAC denied', [
                'user_id' => $user->id,
                'role_id' => $role->role_id,
                'menu_id' => $menu->id,
                'path' => $currentPath,
                'action' => $action,
            ]);
            abort(403, 'Forbidden: You do not have permission.');
        }
    }

    protected function resolveCurrentMenuPath(): string
    {
        $routeUri = Request::route()->uri();
        $segments = explode('/', trim($routeUri, '/')); // menu

        if (($segments[0] ?? '') === 'api') {
            array_shift($segments);
        }

        $segments = array_filter($segments, fn($seg) => !str_starts_with($seg, '{'));

        return '/' . implode('/', $segments);
    }

    protected function resolveMenuFromPath(string $currentPath)
    {
        $menus = Cache::remember('rbac_menus_all', 300, function () {
            return DB::table('menus')
                ->where('is_delete', 0)
                ->select('id', 'name_en', 'menu_route')
                ->get();
        });

        $matched = null;
        $longest = -1;

        foreach ($menus as $menu) {
            $menuPath =$menu->menu_route ?? ''; // /menus
            if ($menuPath === '') continue;

            if ($currentPath === $menuPath || str_starts_with($currentPath, $menuPath . '/')) {
                if (strlen($menuPath) > $longest) {
                    $longest = strlen($menuPath);
                    $matched = $menu;
                }
            }
        }

        return $matched;
    }
}