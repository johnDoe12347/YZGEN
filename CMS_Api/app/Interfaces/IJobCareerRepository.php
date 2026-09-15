<?php

namespace App\Interfaces;

interface IJobCareerRepository
{
    public function getAllJobCareers($pageId = null);
    public function getJobCareerById($id);
    public function createJobCareer(array $data);
    public function updateJobCareer($id, array $data);
    public function deleteJobCareer($id);
    public function getByLng($lng);
    public function dropdownCareer();
    public function searchByKeyword($keyword);
}