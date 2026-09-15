<?php

namespace App\Http\Controllers;

use App\Http\Resources\RoleResource;
use App\Interfaces\IRoleRepository;
use App\Responses\ApiResponse;
use App\Http\Requests\RoleRequest;
use App\Http\Requests\RoleUpdateRequest;
use Illuminate\Support\Facades\Cache;

class RoleController extends RBACController
{
    protected IRoleRepository $roles;
    public function __construct(IRoleRepository $roles)
    {
        $this->roles = $roles;
    }

    public function index()
    {
        try {
            $allRole = request()->query('q');
            if($allRole) {
                $allRoles = $this->roles->dropdownRole();
                return ApiResponse::sendResponse($allRoles, 'Roles retrieved successfully');
            }
            $role = $this->roles->getAll();
            return ApiResponse::sendResponse(RoleResource::collection($role), 'Roles retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve roles');
        }
    }

    public function store(RoleRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $role = $this->roles->create($request->validated());
            return ApiResponse::sendResponse(new RoleResource($role), 'Role created successfully');

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Something went wrong');
        }
    }

    public function show($id)
    {
        try {
            $role = $this->roles->getById($id);
            if(!$role) {
                return ApiResponse::sendResponseFailed([], 'Role not found', 404);
            }
            return ApiResponse::sendResponse(new RoleResource($role), 'Role retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve role');
        }
    }

    public function update(RoleUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $role = $this->roles->getById($id);
            if (!$role) {
                return ApiResponse::sendResponseFailed([], 'Role not found', 404);
            }

            $role =$this->roles->update($id, $request->validated());

            return ApiResponse::sendResponse(new RoleResource($role), 'Role updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update role');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $role=$this->roles->delete($id);

        if (!$role['success']) {

                $status = $role['message'] === 'Role not found' ? 404 : 400;

                return response()->json(['success' => false,'message' => $role['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $role['message'] ], 200);

        }catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete role');
        }
    }
}
