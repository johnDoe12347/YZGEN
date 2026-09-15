<?php

namespace App\Http\Controllers;

use App\Models\Menu;
use App\Models\MenuPermission;
use App\Models\Role;
use App\Models\User;
use Illuminate\Http\Request;

class MenuPermissionController extends Controller
{
    public function index()
    {
        $menus = Menu::with('permissions')->get();
        return view('menuPermissions.index', compact('menus'));
    }
    public function create(Request $request)
    {
        $search = $request->search;
        $menus = Menu::with('permissions')
            ->when($search, function ($q) use ($search) {
                $q->where('menu_name', 'like', "%{$search}%")
                    ->orWhere('menu_for', 'like', "%{$search}%");
            })
            ->paginate(10);
        // Get current user's role
        $role = auth()->user()->role;
        $userRole = Role::where('name', $role)->first();
        if ($userRole && $userRole->is_system_admin == 1) {
            // System Admin → can see all roles
            $roles = Role::all()->pluck('name');
        } else {
            // Non-admin → hide system admin role
            $roles = Role::where('is_system_admin', 0)->get()->pluck('name');
        }
        $roles = $roles->toArray();
        return view('menuPermissions.create', compact('menus', 'roles'));
    }


    public function store(Request $request)
    {
        $permissions = $request->input('permissions', []);
        foreach ($permissions as $menuId => $roles) {
            foreach ($roles as $role => $accessLevel) {
                if ($accessLevel) {
                    // Insert or update
                    MenuPermission::updateOrCreate(
                        [
                            'menu_id'   => $menuId,
                            'role_name' => $role,
                        ],
                        [
                            'access_level' => $accessLevel,
                        ]
                    );
                } else {
                    MenuPermission::where('menu_id', $menuId)
                        ->where('role_name', $role)
                        ->delete();
                }
            }
        }
        return redirect()->back()->with('status', 'Permissions saved successfully!');
    }
}
