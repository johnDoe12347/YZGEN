<?php

namespace App\Interfaces;

interface IUserRoleRepository
{
    public function getAll();
    public function assignRoleToUser(array $data);
    public function removeRoleFromUser($id);
    public function getUserRoles($id);
    public function updateUserRole($id, array $data);
    public function menuPermissionRBAC(int $userId);
}