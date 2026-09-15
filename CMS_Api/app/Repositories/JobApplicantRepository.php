<?php

namespace App\Repositories;
use App\Interfaces\IJobApplicantRepository;
use App\Models\JobApplicantModel;

class JobApplicantRepository implements IJobApplicantRepository
{
    public function getAllJobApplicants()
    {
        $query = JobApplicantModel::where('is_delete', 0);
        return $query->get();
    }

    public function getJobApplicantById($id)
    {
        return JobApplicantModel::where('id', $id)->where('is_delete', false)->first();
    }

    public function createJobApplicant(array $data)
    {
        return JobApplicantModel::create($data)->fresh();
    }

    public function updateJobApplicant($id, array $data)
    {
        $applicant = JobApplicantModel::where('id', $id)->where('is_delete', false)->first();
        if ($applicant) {
            $applicant->update($data);
            return $applicant;
        }
        return null;
    }

    public function deleteJobApplicant($id)
    {
        $applicant = JobApplicantModel::where('id', $id)->where('is_delete', false)->first();
        if ($applicant) {
            $applicant->is_delete = true;
            $applicant->deleted_at = now();
            $applicant->save();
            return true;
        }
        return false;
    }
}