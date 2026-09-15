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
    public function create()
    {
        $menus = Menu::with('permissions')->paginate(10);
        $roles = Role::pluck('name');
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
                    // If empty value, remove existing record
                    MenuPermission::where('menu_id', $menuId)
                        ->where('role_name', $role)
                        ->delete();
                }
            }
        }
        return redirect()->back()->with('status', __('localizationkeys.PermissionSaveSuccessfully'));
    }

    public function deleteSelected(Request $request)
    {
        if (!auth()->user() || auth()->user()->role !== 'Admin') {
            return redirect()->back()->with('error', 'You are not authorized to delete menus.');
        }

        $menuIds = $request->input('delete_menus', []);

        if (empty($menuIds)) {
            return redirect()->back()->with('error', 'No menus selected for deletion.');
        }

        try {
            Menu::whereIn('id', $menuIds)->delete();

            return redirect()->back()->with('status', 'Selected menus deleted successfully.');
        } 
        catch (\Exception $e) {

            \Log::error('Menu deletion failed: '.$e->getMessage());

            return redirect()->back()->with('error', 'Cannot delete menus. Some may be in use.');
        }
    }
}
