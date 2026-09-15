<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IMenuRepository;
use App\Http\Requests\MenuCreateRequest;
use App\Http\Requests\MenuUpdateRequest;
use App\Http\Resources\MenuResource;
use App\Http\Resources\MenuParentChildResource;
use App\Http\Resources\MenuParentChildFooterResource;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class MenuController extends RBACController
{
    protected $menuRepository;
    public function __construct(IMenuRepository $menuRepository)
    {
        $this->menuRepository = $menuRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/menu?lng=en 
    public function getMenuByLng()
    {
        try {
            $lng = request()->query('lng');
            $menus = $this->menuRepository->getMenuByLng($lng);
            return ApiResponse::sendResponse(MenuResource::collection($menus), 'Menus (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Menus');
        }
    }

    public function index()
    {
        try {
            $allMenus = request()->query('q');
            $menuForPermissionRole = request()->query('p');
            if($allMenus) {
                $menus = $this->menuRepository->dropdownMenu();
                return ApiResponse::sendResponse($menus, 'Menus retrieved successfully');
            }

            if($menuForPermissionRole) {
                $menuForPermissionRole = $this->menuRepository->dropdownMenuforPermissionRole();
                return ApiResponse::sendResponse($menuForPermissionRole, 'Menus retrieved successfully');
            }
            $menus = $this->menuRepository->getAll();
            return ApiResponse::sendResponse(MenuResource::collection($menus)->resolve(), 'Menus retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menus');
        }
    }

    public function show($id)
    {
        try {
            $menu = $this->menuRepository->getById($id);
            if (!$menu) {
                return ApiResponse::sendResponseFailed([], 'Menu not found', 404);
            }
            return ApiResponse::sendResponse(new MenuResource($menu), 'Menu retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menu');
        }
    }

    public function store(MenuCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
             Cache::flush();
            $data = $request->validated();
            if($request->hasFile('icon_class_name')){
                $iconfile = $request->file('icon_class_name');
                $path = $iconfile->store('menu_icon','public');
                $data['icon_class_name'] = $path;
            }
            $menu = $this->menuRepository->create($data);
            return ApiResponse::sendResponse(new MenuResource($menu), 'Menu created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create menu');
        }
    }

    public function update(MenuUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
             Cache::flush();
            $menu = $this->menuRepository->getById($id); 
            if (!$menu) {
                return ApiResponse::sendResponseFailed([], 'Menu not found', 404);
            }

            $data = $request->validated();

            if ($request->hasFile('icon_class_name')) {
                // if ($menu->icon_class_name && Storage::disk('public')->exists($menu->icon_class_name)) {
                //     Storage::disk('public')->delete($menu->icon_class_name);
                // }
                
                $iconfile = $request->file('icon_class_name');
                $path = $iconfile->store('menu_icon', 'public');
                $data['icon_class_name'] = $path;
            }

            $updated = $this->menuRepository->update($id, $data);
            
            return ApiResponse::sendResponse(new MenuResource($updated), 'Menu updated successfully');
            
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update menu');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
             Cache::flush();
            $deleted = $this->menuRepository->delete($id);
            if (!$deleted['success']) {

                $status = $deleted['message'] === 'Menu not found' ? 404 : 400;

                return response()->json(['success' => false,'message' => $deleted['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $deleted['message'] ], 200);
        
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete menu');
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/menu/parent_child?lng=en 
    public function getAllMenuChildMenuItemByLng()
    {
        try {

            $lng = request()->query('lng');
                $menus = $this->menuRepository->getAllMenuChildMenuItemByLng($lng);
                return ApiResponse::sendResponse(MenuParentChildResource::collection($menus), 'Menus with child menu items retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve menus with child menu items');
        }
    }
    
    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/menu/parent_child_footer?lng=en 
    public function getAllMenuChildMenuItemFooterByLng()
    {
        try {

            $lng = request()->query('lng');
            $menus = $this->menuRepository->getAllMenuChildMenuItemFooterByLng($lng);
            return ApiResponse::sendResponse(MenuParentChildFooterResource::collection($menus), 'Menus with child menu items retrieved successfully');
          
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve menus with child menu items');
        }
    }

}