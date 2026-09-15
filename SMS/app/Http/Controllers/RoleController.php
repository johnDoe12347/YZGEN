<?php

namespace App\Http\Controllers;

use App\Interfaces\RoleInterface;
use Illuminate\Http\Request;
use App\Models\Role;

class RoleController extends Controller
{
    protected $roleRepo;

    public function __construct(RoleInterface $roleRepo)
    {
        $this->roleRepo = $roleRepo;
    }

    // ------------------ Index ------------------
    public function index()
    {
        $userRoleName = auth()->user()->role;

        // Get logged-in user's role
        $userRole = Role::where('name', $userRoleName)->first();

        if ($userRole && $userRole->is_system_admin == 1) {
            // System Admin → see all roles (paginated)
            $roles = Role::paginate(10); // 10 items per page
        } else {
            // Non-admin → see only non-admin roles (paginated)
            $roles = Role::where('is_system_admin', 0)->paginate(10);
        }

        return view('roles.index', compact('roles'));
    }


    // ------------------ Create Page ------------------
    public function create()
    {
        return view('roles.create');
    }

    // ------------------ Store ------------------
    public function store(Request $request)
    {
        $request->validate([
            'name'            => 'required|string|max:255|unique:roles,name',
            'guard_name'      => 'required|string|max:255',
            'is_system_admin' => 'required|in:0,1',
        ]);

        $this->roleRepo->create($request->only(['name', 'guard_name', 'is_system_admin']));

        return redirect()
            ->route('roles.index')
            ->with('success', __('localizationkeys.RoleCreatedSuccessfully'));
    }

    // ------------------ Edit Page ------------------
    public function edit($id)
    {
        $role = $this->roleRepo->find($id);

        if (!$role) {
            abort(404);
        }

        return view('roles.edit', compact('role'));
    }

    // ------------------ Update ------------------
    public function update(Request $request, $id)
    {
        $request->validate([
            'name'            => 'required|string|max:255|unique:roles,name,' . $id,
            'guard_name'      => 'required|string|max:255',
            'is_system_admin' => 'required|in:0,1',
        ]);

        $this->roleRepo->update($id, $request->only(['name', 'guard_name', 'is_system_admin']));

        return redirect()
            ->route('roles.index')
            ->with('success', __('localizationkeys.RoleUpdatedSuccessfully'));
    }

    // ------------------ Delete ------------------ 
    public function destroy($id)
    {
        $role = $this->roleRepo->find($id);

        if ($role && $role->is_system_admin == 1) {
            // Prevent deleting admin roles
            return redirect()
                ->route('roles.index')
                ->with('error', 'System Admin role cannot be deleted.');
        }

        $this->roleRepo->delete($id);

        return redirect()
            ->route('roles.index')
            ->with('success', __('localizationkeys.RoleDeletedSuccessfully'));
    }
}
