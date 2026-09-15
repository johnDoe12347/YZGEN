<?php

namespace App\Repositories;
use App\Interfaces\IBannerRepository;
use App\Models\BannerModel;

class BannerRepository implements IBannerRepository
{
    public function getAllBanners($pageId = null)
    {
        $query = BannerModel::where('is_delete', false)->orderBy('sort_order', 'asc');
        return $query->get();
    }

    public function dropdownBanner()
    {
        return BannerModel::where('is_delete', 0)->select('id', 'title_en')->get();
    }

    public function getBannerById($id)
    {
        return BannerModel::where('id', $id)->where('is_delete', false)->first();
    }

    public function createBanner(array $data)
    {
        return BannerModel::create($data)->fresh();
    }

    public function updateBanner($id, array $data)
    {
        $banner = BannerModel::where('id', $id)->where('is_delete', false)->first();
        if ($banner) {
            $banner->update($data);
            return $banner;
        }
        return null;
    }

    public function deleteBanner($id)
    {
        $banner = BannerModel::where('id', $id)->where('is_delete', false)->first();
        
        if (!$banner) {
            return [
                'success' => false,
                'message' => 'Banner not found.'
            ];
        }

        $banner->is_delete = true;
        $banner->deleted_at = now();
        $banner->save();

        if (!is_null($banner->sort_delete)) {
            BannerModel::where('is_delete', true)
                ->where('sort_delete', $banner->sort_delete)
                ->where('id', '!=', $banner->id) 
                ->forceDelete();
        }

        return [
            'success' => true,
            'message' => 'Banner deleted successfully.'
        ];
    }

    public function getBannersByPageIdLng($pageId, $lng = null)
    {
        return BannerModel::where('page_id', $pageId)
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->get();
    }

    public function getByLng($lng)
    {
        return BannerModel::where('is_delete', 0)->where('status', 'published')->get();
    }
}