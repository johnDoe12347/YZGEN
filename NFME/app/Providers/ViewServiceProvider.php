<?php

namespace App\Providers;

use Illuminate\Support\Facades\View;
use Illuminate\Support\ServiceProvider;
use App\Models\Menu;
use Illuminate\Support\Facades\Auth;

class ViewServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        // Share $menus with all views that use layouts.left-menu
        View::composer('layouts.left-menu', function ($view) {
    $user = Auth::user();

    if ($user) {
        $role = $user->role;
            $menus = Menu::with([
                    'children' => function ($q) {
                        $q->orderBy('menu_order', 'asc'); 
                    },
                    'children.permissions' => function ($query) use ($role) {
                        $query->where('role_name', $role);
                    },
                    'permissions' => function ($query) use ($role) {
                        $query->where('role_name', $role);
                    }
                ])
                ->whereNull('parent_id') 
                ->orderBy('parent_menu_order', 'asc') 
                ->get();

                $view->with('menus', $menus);
            } else {
                $view->with('menus', collect());
            }
        });
    }
}
