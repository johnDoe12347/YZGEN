<?php

namespace App\Http\Controllers;

use App\Interfaces\IPageRepository;
use App\Http\Requests\PageCreateRequest;
use App\Http\Requests\PageUpdateRequest;
use App\Http\Resources\PageResource;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class PageController extends RBACController
{
    protected IPageRepository $pageRepository;

    public function __construct(IPageRepository $pageRepository)
    {
        $this->pageRepository = $pageRepository;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/page?lng=en 
    public function getPageByLng()
    {
        try {
            $lng = request()->query('lng');
            $pages = $this->pageRepository->getPageByLng($lng);
            return ApiResponse::sendResponse(PageResource::collection($pages), 'Pages (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Pages');
        }
    }

    public function index()
    {
        try {
            $allPages = request()->query('q');
            if ($allPages) {
                $pages = $this->pageRepository->dropdownPage();
                return ApiResponse::sendResponse($pages, 'Pages retrieved successfully');
            }
            $menuId = request()->query('menu_id');
            $menuItem = request()->query('menu_item_id');
            $content = request()->query('content');
            $title = request()->query('title');
            $pages = $this->pageRepository->getAllPages($menuId, $menuItem, $content, $title);
            return ApiResponse::sendResponse(PageResource::collection($pages)->resolve(), 'Pages retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve pages');
        }
    }

    public function show($id)
    {
        try {
            $page = $this->pageRepository->getPageById($id);
            if (!$page) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }
            return ApiResponse::sendResponse(new PageResource($page), 'Page retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve page');
        }
    }

    public function store(PageCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();
            if ($request->hasFile('featured_mobile_image_left')) {
                $file = $request->file('featured_mobile_image_left');
                $path = $file->store('pages/featured_mobile_images_left', 'public');
                $data['featured_mobile_image_left'] = $path;
            }
            if ($request->hasFile('featured_mobile_image_right')) {
                $file = $request->file('featured_mobile_image_right');
                $path = $file->store('pages/featured_mobile_images_right', 'public');
                $data['featured_mobile_image_right'] = $path;
            }

            if ($request->hasFile('featured_desktop_image_left')) {
                $file = $request->file('featured_desktop_image_left');
                $path = $file->store('pages/featured_desktop_images_left', 'public');
                $data['featured_desktop_image_left'] = $path;
            }

            if ($request->hasFile('featured_desktop_image_right')) {
                $file = $request->file('featured_desktop_image_right');
                $path = $file->store('pages/featured_desktop_images_right', 'public');
                $data['featured_desktop_image_right'] = $path;
            }
            if ($request->hasFile('video_url')) {
                $file = $request->file('video_url');
                $path = $file->store('pages/videos', 'public');
                $data['video_url'] = $path;
            }
            $page = $this->pageRepository->createPage($data);
            return ApiResponse::sendResponse(new PageResource($page), 'Page created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create page');
        }
    }

    public function update(PageUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            Cache::flush();
            $data = $request->validated();
            $page = $this->pageRepository->getPageById($id);
            if (!$page) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }
            if ($request->hasFile('featured_mobile_image_left')) {
                $file = $request->file('featured_mobile_image_left');
                $path = $file->store('pages/featured_mobile_images_left', 'public');
                $data['featured_mobile_image_left'] = $path;
            }
            if ($request->hasFile('featured_mobile_image_right')) {
                $file = $request->file('featured_mobile_image_right');
                $path = $file->store('pages/featured_mobile_images_right', 'public');
                $data['featured_mobile_image_right'] = $path;
            }

            if ($request->hasFile('featured_desktop_image_left')) {
                $file = $request->file('featured_desktop_image_left');
                $path = $file->store('pages/featured_desktop_images_left', 'public');
                $data['featured_desktop_image_left'] = $path;
            }

            if ($request->hasFile('featured_desktop_image_right')) {
                $file = $request->file('featured_desktop_image_right');
                $path = $file->store('pages/featured_desktop_images_right', 'public');
                $data['featured_desktop_image_right'] = $path;
            }
            if ($request->hasFile('video_url')) {
                $file = $request->file('video_url');
                $path = $file->store('pages/videos', 'public');
                $data['video_url'] = $path;
            }
            $page = $this->pageRepository->updatePage($id, $data);
            return ApiResponse::sendResponse(new PageResource($page), 'Page updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update page');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        Cache::flush();
        try {
            $result = $this->pageRepository->deletePage($id);

            if (!$result['success']) {

                $status = $result['message'] === 'Page not found.' ? 404 : 400;

                return response()->json(['success' => false, 'message' => $result['message']], $status);
            }

            return response()->json(['success' => true, 'message' => $result['message']], 200);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete page');
        }
    }
    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/page/menu_item_id/12?lng=en 
    public function getPageByMenuItemIdLng($menuItemId = null)
    {
        try {
            $lng = request()->query('lng');
            $pages = $this->pageRepository->getPageByMenuItemId($menuItemId, $lng);
            if ($pages->isEmpty()) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }

            return ApiResponse::sendResponse(PageResource::collection($pages), 'Page retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], $e->getMessage(), 500);
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/page/menu_item_id/{menuItemId?}/category_id/1?lng=en 
    public function getPageByMenuItemAndCategoryLng($menuItemId, $categoryId)
    {
        try {
            $lng = request()->query('lng');

            $pages = $this->pageRepository->getPageByMenuItemAndCategory($menuItemId, $categoryId, $lng);

            if ($pages->isEmpty()) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }

            return ApiResponse::sendResponse(PageResource::collection($pages), 'Page retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], $e->getMessage(), 500);
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/page/template_no/4?lng=en 
    public function getByTemplateNoLng($templateNo)
    {
        try {
            $lng = request()->query('lng');
            $pages = $this->pageRepository->getByTemplateNo($templateNo, $lng);
            if ($pages->isEmpty()) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }
            return ApiResponse::sendResponse(PageResource::collection($pages), 'Page retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], $e->getMessage(), 500);
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/page/menu_item_id/12/published_preview?lng=en 
    public function getPageByMenuItemIdAndPublicPreviewLng($menuItemId = null)
    {
        try {
            $lng = request()->query('lng');
            $pages = $this->pageRepository->getPageByMenuItemIdAndPublicPreview($menuItemId, $lng);
            if ($pages->isEmpty()) {
                return ApiResponse::sendResponseFailed([], 'Page not found', 404);
            }

            return ApiResponse::sendResponse(PageResource::collection($pages), 'Page retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], $e->getMessage(), 500);
        }
    }
}
