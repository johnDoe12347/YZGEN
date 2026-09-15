<?php

namespace App\Http\Controllers;
use App\Responses\ApiResponse;
use App\Interfaces\IBannerRepository;
use App\Http\Requests\BannerCreateRequest;
use App\Http\Requests\BannerUpdateRequest;
use App\Http\Resources\BannerResource;
use App\Repositories\BannerRepository;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;

class BannerController extends RBACController
{
    protected BannerRepository $bannerRepository;
    protected string $menuKey = 'Banners';

    public function __construct(IBannerRepository $bannerRepository)
    {
        $this->bannerRepository = $bannerRepository;
    }

    public function index()
    {
        try {
            $allBanners = request()->query('q');
            if($allBanners) {
                $banners = $this->bannerRepository->dropdownBanner();
                return ApiResponse::sendResponse($banners, 'Banners retrieved successfully');
            }
            $pageId = request()->query('page_id');
            $banners = $this->bannerRepository->getAllBanners($pageId);
            return ApiResponse::sendResponse(BannerResource::collection($banners)->resolve(), 'Banners retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve banners');
        }
    }

    public function show($id)
    {
        try {
            $banner = $this->bannerRepository->getBannerById($id);
            if (!$banner) {
                return ApiResponse::sendResponseFailed([], 'Banner not found', 404);
            }
            return ApiResponse::sendResponse(new BannerResource($banner), 'Banner retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve banner');
        }
    }

    public function store(BannerCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
            Cache::flush();
            $data = $request->validated();

            // desktop + mobile size (same all languages)
            $desktopSizeSaved = false;
            $mobileSizeSaved = false;

            $imageMap = [
                'image_desktop_url_en',
                'image_desktop_url_my',
                'image_desktop_url_ch',
                'image_mobile_url_en',
                'image_mobile_url_my',
                'image_mobile_url_ch',
            ];
            foreach ($imageMap as $field) {
                if (!$request->hasFile($field)) {
                    continue;
                }
                $file = $request->file($field);
                $path = $file->store('banners', 'public');
                $data[$field] = $path;

                // Save desktop size only once
                if (str_contains($field, 'desktop') && !$desktopSizeSaved) {
                    $data['image_desktop_size'] = $file->getSize();
                    $desktopSizeSaved = true;
                }
                // Save mobile size only once
                if (str_contains($field, 'mobile') && !$mobileSizeSaved) {
                    $data['image_mobile_size'] = $file->getSize();
                    $mobileSizeSaved = true;
                }
            }
            $banner = $this->bannerRepository->createBanner($data);
            return ApiResponse::sendResponse(new BannerResource($banner),'Banner created successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed(['error' => $e->getMessage()],'Failed to create banner');
        }
    }

    public function update(BannerUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            cache()->flush();
            $data = $request->validated();
            // desktop + mobile size (same all languages)
            $desktopSizeSaved = false;
            $mobileSizeSaved = false;
            $imageMap = [
                'image_desktop_url_en',
                'image_desktop_url_my',
                'image_desktop_url_ch',
                'image_mobile_url_en',
                'image_mobile_url_my',
                'image_mobile_url_ch',
            ];
            foreach ($imageMap as $field) {
                if (!$request->hasFile($field)) {
                    continue;
                }
                $file = $request->file($field);
                $path = $file->store('banners', 'public');
                $data[$field] = $path;

                // Save desktop size only once
                if (str_contains($field, 'desktop') && !$desktopSizeSaved) {
                    $data['image_desktop_size'] = $file->getSize();
                    $desktopSizeSaved = true;
                }
                // Save mobile size only once
                if (str_contains($field, 'mobile') && !$mobileSizeSaved) {
                    $data['image_mobile_size'] = $file->getSize();
                    $mobileSizeSaved = true;
                }
            }   
            $updatedBanner = $this->bannerRepository->updateBanner($id, $data);
            if (!$updatedBanner) {
                return ApiResponse::sendResponseFailed([], 'Banner not found', 404);
            }
            return ApiResponse::sendResponse(new BannerResource($updatedBanner), 'Banner updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update banner');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            cache()->flush();
            $result = $this->bannerRepository->deleteBanner($id);

        if (!$result['success']) {

            $status = $result['message'] === 'Banner not found.' ? 404: 400;

            return response()->json(['success' => false, 'message' => $result['message']], $status);
        }

        return response()->json(['success' => true, 'message' => $result['message']], 200);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete banner');
        }   
        
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/banner/page_id/1?lng=en 
    public function getBannersByPageIdLng($pageId)
    {
        try {
            $lng = request()->query('lng');
            $banners = $this->bannerRepository->getBannersByPageIdLng($pageId, $lng);
            return ApiResponse::sendResponse(BannerResource::collection($banners), 'Banners retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve banners');
        }
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/banner?lng=en 
    public function getBannerByLng()
    {
        try {
            $lng = request()->query('lng');
            $banners = $this->bannerRepository->getByLng($lng);
            return ApiResponse::sendResponse(BannerResource::collection($banners), 'Banners (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve banners');
        }
    }
}