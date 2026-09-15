<?php

namespace App\Http\Controllers;

use App\Interfaces\IPermissionRepository;
use App\Http\Requests\PermissionCreateRequest;
use App\Http\Requests\PermissionUpdateRequest;
use App\Responses\ApiResponse;
use App\Http\Resources\PermissionResource;

class PermissionController extends RBACController
{
    protected IPermissionRepository $permissionRepo;

    public function __construct(IPermissionRepository $permissionRepo)
    {
        $this->permissionRepo = $permissionRepo;
    }

    public function index()
    {
        try {
            $allPermission = request()->query('q');
            if($allPermission) {
                $permission = $this->permissionRepo->dropdownPermission();
                return ApiResponse::sendResponse($permission, 'Permission retrieved successfully');
            }
            $permissions = $this->permissionRepo->getAll();
            return ApiResponse::sendResponse(PermissionResource::collection($permissions), 'Permissions retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve permissions');
        }
    }

    public function show($id)
    {
        try {
            $permission = $this->permissionRepo->getById($id);
            if (!$permission) {
                return ApiResponse::sendResponseFailed([], 'Permission not found', 404);
            }
            return ApiResponse::sendResponse(new PermissionResource($permission), 'Permission retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve permission');
        }
    }

    public function store(PermissionCreateRequest $request)
    {
        try {
            $data = $request->validated();
            $permission = $this->permissionRepo->create($data);
            return ApiResponse::sendResponse(new PermissionResource($permission), 'Permission created successfully', 201);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create permission');
        }
    }

    public function update(PermissionUpdateRequest $request, $id)
    {
        try {
            $data = $request->validated();
            $permission = $this->permissionRepo->update($id, $data);
            if (!$permission) {
                return ApiResponse::sendResponseFailed([], 'Permission not found', 404);
            }
            return ApiResponse::sendResponse(new PermissionResource($permission), 'Permission updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update permission');
        }
    }

    public function destroy($id)
    {
        try {
            $result = $this->permissionRepo->delete($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Permission not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);

        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete permission');
        }
    }
}