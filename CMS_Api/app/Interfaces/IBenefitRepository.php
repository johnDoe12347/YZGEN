<?php

namespace App\Interfaces;

interface IBenefitRepository
{
    public function getAllBenefit($pageId = null);
    public function dropdownBenefit();
    public function getBenefitById($id);
    public function createBenefit(array $data);
    public function updateBenefit($id, array $data);
    public function deleteBenefit($id);
    public function getByLng($lng);
}