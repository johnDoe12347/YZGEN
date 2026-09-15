<?php

namespace App\Interfaces;

interface IBranchRepository
{
    public function getAll($departmentId = null, $cityId = null, $townshipId = null, $regionStateId = null,$distinctId = null);
    public function getById($id);
    public function createBranch(array $data);
    public function updateBranch($id, array $data);
    public function deleteBranch($id);
    public function getBranchByLng($lng);
    public function getHeadOffice();
    public function dropdownBranch();
    public function onlyBranchType();
    public function seachBranch($q);
}