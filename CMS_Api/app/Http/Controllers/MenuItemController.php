<?php

namespace App\Http\Controllers;

use App\Responses\ApiResponse;
use App\Interfaces\IMenuItemRepository;
use App\Http\Requests\MenuItemCreateRequest;
use App\Http\Requests\MenuItemUpdateRequest;
use App\Http\Resources\MenuItemResource;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class  MenuItemController extends RBACController
{
    protected IMenuItemRepository $menuItemRepository;

    public function __construct(IMenuItemRepository $menuItemRepository)
    {
        $this->menuItemRepository = $menuItemRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/menu-item?lng=en 
    public function getMenuItemByLng()
    {
        try {
            $lng = request()->query('lng');
            $menuItems = $this->menuItemRepository->getMenuItemByLng($lng);
            return ApiResponse::sendResponse(MenuItemResource::collection($menuItems), 'Menu items (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Menu items');
        }
    }

    public function index()
    {
        try {
            $lng = request()->query('lng');
            $allMenuItems = request()->query('q');
            if($lng) {
                $menuItems = $this->menuItemRepository->getMenuItemByLng($lng);
                return ApiResponse::sendResponse(MenuItemResource::collection($menuItems), 'Menu items retrieved successfully');
            }
            if($allMenuItems) {
                $menuItems = $this->menuItemRepository->dropdownMenuItem();
                return ApiResponse::sendResponse($menuItems, 'Menu items retrieved successfully');
            }
            $menuItems = $this->menuItemRepository->getAll();
            return ApiResponse::sendResponse(MenuItemResource::collection($menuItems)->resolve(), 'Menu items retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menu items');
        }
    }

    public function show($id)
    {
        try {
            $menuItem = $this->menuItemRepository->getById($id);
            if (!$menuItem) {
                return ApiResponse::sendResponseFailed([], 'Menu item not found', 404);
            }
            return ApiResponse::sendResponse(new MenuItemResource($menuItem), 'Menu item retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve menu item');
        }
    }

    public function store(MenuItemCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $data = $request->validated();
            if($request->hasFile('icon_class_name')){
                $iconfile = $request->file('icon_class_name');
                $path = $iconfile->store('menu_item_icon','public');
                $data['icon_class_name'] = $path;
            }
            $menuItem = $this->menuItemRepository->create($data);
            return ApiResponse::sendResponse(new MenuItemResource($menuItem), 'Menu item created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create menu item');
        }
    }

    public function update(MenuItemUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $menuItem = $this->menuItemRepository->getById($id); 
            if (!$menuItem) {
                return ApiResponse::sendResponseFailed([], 'Menu Item not found', 404);
            }

            $data = $request->validated();

            if ($request->hasFile('icon_class_name')) {
                // if ($menuItem->icon_class_name && Storage::disk('public')->exists($menuItem->icon_class_name)) {
                //     Storage::disk('public')->delete($menuItem->icon_class_name);
                // }
                
                $iconfile = $request->file('icon_class_name');
                $path = $iconfile->store('menu_item_icon', 'public');
                $data['icon_class_name'] = $path;
            }

            $updated = $this->menuItemRepository->update($id, $data);
            
            return ApiResponse::sendResponse(new MenuItemResource($updated), 'Menu Item updated successfully');
            
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update menu item');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->menuItemRepository->delete($id);
                     if (!$deleted['success']) {

                $status = $deleted['message'] === 'Menu Item not found' ? 404 : 400;

                return response()->json(['success' => false,'message' => $deleted['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $deleted['message'] ], 200);
        
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete menu item');
        }
    }

}   