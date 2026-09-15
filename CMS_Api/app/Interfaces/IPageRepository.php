<?php

namespace App\Interfaces;

interface IPageRepository
{
    public function getAllPages($menuId = null,$menuItem =null, $content =null, $title =null);
    public function getPageById($id);
    public function createPage(array $data);
    public function updatePage($id, array $data);
    public function deletePage($id);
    public function getPageByLng($lng);
    public function getPageByMenuItemId($menuItemId);
    public function getPageByMenuItemAndCategory($menuItemId, $categoryId, $lng = null);
    public function dropdownPage();
    public function getByTemplateNo($templateNo);
    public function getPageByMenuItemIdAndPublicPreview($menuItemId);
    
}