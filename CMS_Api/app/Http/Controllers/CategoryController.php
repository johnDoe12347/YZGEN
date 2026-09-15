<?php

namespace App\Http\Controllers;

use App\Http\Requests\CategoryCreateRequest;
use App\Responses\ApiResponse;
use App\Http\Resources\CategoryResource;
use App\Http\Resources\CategoryParentChildResource;
use App\Http\Requests\CategoryUpdateRequest;
use App\Interfaces\ICategoryRepository;
use Illuminate\Support\Facades\Cache;

class CategoryController extends RBACController
{
    protected ICategoryRepository $categories;
    public function __construct(ICategoryRepository $categories)
    {
        $this->categories = $categories;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/category?lng=en 
    public function getCategoryByLng()
    {
        try {
            $lng = request()->query('lng');
            $categories = $this->categories->getByLang($lng);
            return ApiResponse::sendResponse(CategoryResource::collection($categories), 'Categories (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Categories');
        }
    }

    public function index()
    {
        try{
            $allCategories = request()->query('q');
            if($allCategories) {
                $category = $this->categories->dropdownCategory();
                return ApiResponse::sendResponse($category, 'Categories retrieved successfully');
            }
            $categories = $this->categories->getAll();
            return ApiResponse::sendResponse(CategoryResource::collection($categories)->resolve(), 'Categories retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([],'Failed to retrieve categories');

        }
    }

    public function show($id)
    {
        try {
            $category = $this->categories->getById($id);
            if (!$category) {
                return ApiResponse::sendResponseFailed([], 'Category not found', 404);
            }
            return ApiResponse::sendResponse(new CategoryResource($category), 'Category retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve category');
        }
    }

    public function getBylang($lng)
    {
        try {
            $categories = $this->categories->getByLang($lng);
            return ApiResponse::sendResponse(CategoryResource::collection($categories), 'Categories retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve categories');
        }
    }

    public function store(CategoryCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        Cache::flush();
        try {
            $category = $this->categories->create($request->validated());
            return ApiResponse::sendResponse(new CategoryResource($category), 'Category created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create category');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $deleted = $this->categories->delete($id);

            if (!$deleted['success']) {

                $status = $deleted['message'] === 'Category not found' ? 404 : 400;

                return response()->json(['success' => false,'message' => $deleted['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $deleted['message'] ], 200);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete category');
        }
    }
    public function update(CategoryUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        Cache::flush();
        try {
            $category = $this->categories->getById($id);
            if (!$category) {
                return ApiResponse::sendResponseFailed([], 'Category not found', 404);
            }
            $category->update($request->validated());
            return ApiResponse::sendResponse(new CategoryResource($category), 'Category updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update category');
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/category/parent_child?lng=en 
    public function getParentChildByLng()
    {
        try {
             $lng = request()->query('lng');
            $category = $this->categories->getParentChildByLng($lng);
            return ApiResponse::sendResponse(CategoryParentChildResource::collection($category), 'Category with child  retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Category with child');
        }
    }

}