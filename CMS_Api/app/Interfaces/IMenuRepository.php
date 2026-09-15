<?php

namespace App\Interfaces;

interface IMenuRepository
{
    public function getAll();
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function getMenuByLng($lng);
    public function getAllMenuChildMenuItem();
    public function getAllMenuChildMenuItemByLng($lng);
    public function dropdownMenu();
    public function dropdownMenuforPermissionRole();
    public function getAllMenuChildMenuItemFooterByLng($lng);
}