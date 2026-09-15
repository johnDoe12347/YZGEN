<?php

namespace App\Repositories;
use App\Models\JobCareerModel;
use App\Interfaces\IJobCareerRepository;

class JobCareerRepository implements IJobCareerRepository
{
    public function getAllJobCareers($pageId = null)
    {
        $query = JobCareerModel::with('benefits')->where('is_delete', false);
        if ($pageId !== null) {
            $query->where('menu_id', $pageId);
        }
        return $query->get();
    }

    public function dropdownCareer()
    {
        return JobCareerModel::where('is_delete',0)->select('id','job_title_en')->get();
    }

    public function getJobCareerById($id)
    {
        return JobCareerModel::with('benefits')
            ->where('id', $id)
            ->where('is_delete', false)
            ->first();
    }

    public function createJobCareer(array $data)
    {
        $benefitIds = $data['benefit_ids'] ?? [];
        unset($data['benefit_ids']);

        $jobCareer = JobCareerModel::create($data);

        if (!empty($benefitIds)) {
            $jobCareer->benefits()->sync($benefitIds);
        }

        return $jobCareer->fresh();
    }

    public function updateJobCareer($id, array $data)
    {
        $jobCareer = JobCareerModel::where('id', $id)->where('is_delete', false)->first();
        
        if ($jobCareer) {
            $benefitIds = $data['benefit_ids'] ?? [];

            unset($data['benefit_ids']);

            $jobCareer->update($data);
            $jobCareer->benefits()->sync($benefitIds);
            
            return $jobCareer;
        }
        return null;
    }
    
    public function deleteJobCareer($id)
    {
        $jobCareer = JobCareerModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$jobCareer) {
            return [
                'success' => false,
                'message' => 'Job Career not found.'
            ];
        }

        if ($jobCareer->jobApplicants()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Job Career because it is referenced by Job Applicants.'
            ];
        }

        $jobCareer->is_delete = 1;
        $jobCareer->deleted_at = now();
        $jobCareer->save();

        return [
            'success' => true,
            'message' => 'Job Career deleted successfully.'
        ];
    }

    public function getByLng($lng)
    {
        return JobCareerModel::with(['category', 'menu', 'menuItem', 'department', 'branch', 'benefits'])
            ->where('is_delete', false)
            ->get();
    }

    public function searchByKeyword($keyword)
    {
        if (!$keyword) {
            return collect();
        }

        return JobCareerModel::with([
                'category',
                'menu',
                'menuItem',
                'department',
                'branch',
                'benefits'
            ])
            ->where(function ($q) {
                $q->whereNull('is_delete')
                ->orWhere('is_delete', 0);
            })
            ->where(function ($query) use ($keyword) {

                $query->where('job_title_en', 'LIKE', "%{$keyword}%")
                    ->orWhere('job_title_my', 'LIKE', "%{$keyword}%")
                    ->orWhereHas('branch', function ($q) use ($keyword) {
                        $q->where('name_en', 'LIKE', "%{$keyword}%")
                            ->orWhere('name_my', 'LIKE', "%{$keyword}%")
                            ->orWhereHas('city', function ($city) use ($keyword) {
                                $city->where('name_en', 'LIKE', "%{$keyword}%")
                                    ->orWhere('name_my', 'LIKE', "%{$keyword}%");
                            });
                    });

            })
            ->get();
    }
    
}