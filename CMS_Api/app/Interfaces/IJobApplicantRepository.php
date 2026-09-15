<?php

namespace App\Interfaces;

interface IJobApplicantRepository
{
    public function getAllJobApplicants();
    public function getJobApplicantById($id);
    public function createJobApplicant(array $data);
    public function updateJobApplicant($id, array $data);
    public function deleteJobApplicant($id);
}