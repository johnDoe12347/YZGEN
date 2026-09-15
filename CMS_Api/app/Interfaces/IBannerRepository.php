<?php

namespace App\Interfaces;

interface IBannerRepository
{
    public function getAllBanners($pageId = null);
    public function dropdownBanner();
    public function getBannerById($id);
    public function createBanner(array $data);
    public function updateBanner($id, array $data);
    public function deleteBanner($id);
    public function getBannersByPageIdLng($pageId);
    public function getByLng($lng);
}