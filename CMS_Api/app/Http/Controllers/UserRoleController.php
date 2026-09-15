<?php

namespace App\Http\Controllers;

use App\Http\Resources\UserRoleResource;
use App\Http\Resources\RBACResource;
use App\Interfaces\IUserRoleRepository;
use App\Http\Requests\UserRoleRequest;
use App\Http\Requests\UserRoleUpdateRequest;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class UserRoleController extends RBACController
{
    protected IUserRoleRepository $userRoleRepository;

    public function __construct(IUserRoleRepository $userRoleRepository)
    {
        $this->userRoleRepository = $userRoleRepository;
    }

    public function index()
    {
        try {
            $userRoles = $this->userRoleRepository->getAll();
            return ApiResponse::sendResponse(UserRoleResource::collection($userRoles)->resolve(), 'User roles retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve user roles');
        }
    }

    public function store(UserRoleRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
             Cache::flush();
            $data = $request->validated();
            $userRole = $this->userRoleRepository->assignRoleToUser($data);
            if (is_array($userRole) && isset($userRole['success']) && $userRole['success'] === false) {
                return ApiResponse::sendResponseFailed([], $userRole['message'],400);
            }
            return ApiResponse::sendResponse(new UserRoleResource($userRole), 'Role assigned to user successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to assign role to user');
        }
    }

    public function show($id)
    {
        try {
            $userRoles = $this->userRoleRepository->getUserRoles($id);
            if (!$userRoles) {
                return ApiResponse::sendResponseFailed([], 'User roles not found', 404);
            }
            return ApiResponse::sendResponse(new UserRoleResource($userRoles), 'User roles retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve user roles');
        }
    }

    public function update(UserRoleUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $data = $request->validated();
            $userRole = $this->userRoleRepository->updateUserRole($id, $data);
            if (!$userRole) {
                return ApiResponse::sendResponseFailed([], 'User role not found', 404);
            }
            if (is_array($userRole) && isset($userRole['success']) && $userRole['success'] === false) {
                return ApiResponse::sendResponseFailed([], $userRole['message'],400);
            }
            return ApiResponse::sendResponse(new UserRoleResource($userRole), 'User role updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update user role');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $role =$this->userRoleRepository->removeRoleFromUser($id);
            if(!$role){
                return ApiResponse::sendResponseFailed([], 'User role not found', 404);
            }
            return ApiResponse::sendResponse([], 'Role removed from user successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to remove role from user');
        }
    }

    public function menuPermissionRBAC(int $userId)
     {
        try {
            $rbacData = $this->userRoleRepository->menuPermissionRBAC($userId);
            return ApiResponse::sendResponse($rbacData, 'RBAC data retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve RBAC data');
        }
     }

}