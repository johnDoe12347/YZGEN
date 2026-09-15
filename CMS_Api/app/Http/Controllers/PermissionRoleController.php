<?php

namespace App\Http\Controllers;

use App\Interfaces\IPermissionRoleRepository;
use App\Http\Requests\PermissionRoleCreateRequest;
use App\Http\Requests\PermissionRoleUpdateRequest;
use App\Responses\ApiResponse;
use App\Http\Resources\PermissionRoleResource;
use Illuminate\Support\Facades\Cache;

class PermissionRoleController extends RBACController
{
    protected IPermissionRoleRepository $permissionRoleRepo;

    public function __construct(IPermissionRoleRepository $permissionRoleRepo)
    {
        $this->permissionRoleRepo = $permissionRoleRepo;
    }

    public function index()
    {
        try {
            $permissions = $this->permissionRoleRepo->getAll();
            return ApiResponse::sendResponse(PermissionRoleResource::collection($permissions), 'Permissions Role retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve permissions role');
        }
    }

    public function show($id)
    {
        try {
            $permission = $this->permissionRoleRepo->getById($id);
            if (!$permission) {
                return ApiResponse::sendResponseFailed([], 'Permission not found', 404);
            }
            return ApiResponse::sendResponse(new PermissionRoleResource($permission), 'Permission Role retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve permission role');
        }
    }

    public function store(PermissionRoleCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();
            $permission = $this->permissionRoleRepo->create($data);
            if (is_array($permission) && isset($permission['success']) && $permission['success'] === false) {
                return ApiResponse::sendResponseFailed([], $permission['message'],400);
            }
            return ApiResponse::sendResponse(new PermissionRoleResource($permission), 'Permission Role created successfully', 201);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create permission role');
        }
    }

    public function update(PermissionRoleUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $data = $request->validated();
            $permission = $this->permissionRoleRepo->update($id, $data);
            if (!$permission) {
                return ApiResponse::sendResponseFailed([], 'Permission Role not found', 404);
            }
            return ApiResponse::sendResponse(new PermissionRoleResource($permission), 'Permission Role updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update permission role');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $deleted = $this->permissionRoleRepo->delete($id);
            if (!$deleted) {
                return ApiResponse::sendResponseFailed([], 'Permission Role not found', 404);
            }
            return ApiResponse::sendResponse([], 'Permission Role deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete permission role');
        }
    }
}