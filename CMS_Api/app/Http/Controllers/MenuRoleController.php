<?php

namespace App\Http\Controllers;

use App\Http\Resources\MenuRoleResource;
use App\Interfaces\IMenuRoleRepository;
use App\Responses\ApiResponse;
use App\Http\Requests\MenuRoleCreateRequest;
use App\Http\Requests\MenuRoleUpdateRequest;
use Illuminate\Support\Facades\Cache;

class MenuRoleController extends RBACController
{
    protected IMenuRoleRepository $menuRoles;

    public function __construct(IMenuRoleRepository $menuRoles)
    {
        $this->menuRoles = $menuRoles;
    }

    public function index()
    {
        try {
            $data = $this->menuRoles->getAll();

            return ApiResponse::sendResponse(MenuRoleResource::collection($data),'Menu Roles retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menu roles');
        }
    }

    public function store(MenuRoleCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $this->menuRoles->create($request->validated());

            return ApiResponse::sendResponse(new MenuRoleResource($data),'Menu Role created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Something went wrong');
        }
    }

    public function show($id)
    {
        try {
            $data = $this->menuRoles->getById($id);

            if (!$data) {
                return ApiResponse::sendResponseFailed([], 'Menu Role not found', 404);
            }

            return ApiResponse::sendResponse(new MenuRoleResource($data),'Menu Role retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menu role');
        }
    }

    public function update(MenuRoleUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $check = $this->menuRoles->getById($id);

            if (!$check) {
                return ApiResponse::sendResponseFailed([], 'Menu Role not found', 404);
            }

            $data = $this->menuRoles->update($id, $request->validated());

            return ApiResponse::sendResponse(new MenuRoleResource($data),'Menu Role updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update menu role');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            Cache::flush();
            $result = $this->menuRoles->delete($id);

            if (!$result) {
                return ApiResponse::sendResponseFailed([], 'Menu Role not found', 404);
            }

            return ApiResponse::sendResponse([], 'Menu Role deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete menu role');
        }
    }
}