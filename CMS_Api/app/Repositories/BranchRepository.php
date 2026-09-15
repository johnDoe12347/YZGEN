<?php

namespace App\Repositories;
use App\Interfaces\IBranchRepository;
use App\Models\BranchModel;

class BranchRepository implements IBranchRepository
{
    public function getAll($departmentId = null, $cityId = null, $townshipId = null, $regionStateId = null,$distinctId = null)
    {
        $branches = BranchModel::where('is_delete', 0);

        if ($departmentId) {
            $branches->where('department_id', $departmentId);
        }

        if ($cityId) {
            $branches->where('city_id', $cityId);
        }

        if ($townshipId) {
            $branches->where('township_id', $townshipId);
        }

        if ($regionStateId) {
            $branches->where('region_state_id', $regionStateId);
        }

        if ($distinctId) {
            $branches->where('distinct_id', $distinctId);
        }

        return $branches->get();
    }

    public function dropdownBranch()
    {
        return BranchModel::where('is_delete',0)->select('id','name_en')->get();
    }

    public function onlyBranchType()
    {
        return BranchModel::where('is_delete', 0)->where(function ($query) {
                $query->where('type', 'Branch')
                    ->orWhere('type', 'Head Office');
            })->select('id','name_en')->get();
    }

    public function getById($id)
    {
        $branch = BranchModel::where('id', $id)->where('is_delete', 0)->first();
        return $branch; 
    }

    public function createBranch(array $data)
    {
       $branch = BranchModel::create($data);
       return $branch->fresh();
    }

    public function updateBranch($id, array $data)
    {
        $branch = BranchModel::where('id', $id)->where('is_delete', 0)->first();
        if ($branch) {
            $branch->update($data);
            return $branch;
        }
        return null;
    }

    public function deleteBranch($id)
    {
        $branch = BranchModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$branch) {
            return [
                'success' => false,
                'message' => 'Branch not found.'
            ];
        }

        if ($branch->jobCareers()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Branch because it is referenced by Job Careers.'
            ];
        }

        BranchModel::where('is_delete', 1)
            ->where(function ($query) use ($branch) {
                $query->where('name_en', $branch->name_en);
                if ($branch->name_my) {
                    $query->orWhere('name_my', $branch->name_my);
                }
                if ($branch->name_ch) {
                    $query->orWhere('name_ch', $branch->name_ch);
                }
            })
            ->forceDelete();

        $branch->is_delete = 1;
        $branch->deleted_at = now();
        $branch->save();

        return [
            'success' => true,
            'message' => 'Branch deleted successfully.'
        ];
    }

    public function getBranchByLng($lng)
    {
        $branches = BranchModel::where('is_delete', 0)->where('status', 'published')->get();
        return $branches;
    }

    public function getHeadOffice()
    {
        return BranchModel::where('is_delete', 0)
            ->where('status', 'published')
            ->where('type', 'Head Office')
            ->get();
    }

    public function seachBranch($q)
    {
        if (!$q) {
            return collect();
        }

        return BranchModel::where('is_delete', 0)
            ->where(function ($query) use ($q) {
                $query->where('name_en', 'LIKE', "%{$q}%")
                       ->orWhere('name_my', 'LIKE', "%{$q}%")
                    ->orWhereHas('city', function ($sub) use ($q) {
                        $sub->where('name_en', 'LIKE', "%{$q}%")
                            ->orWhere('name_my', 'LIKE', "%{$q}%");
                    })
                    ->orWhereHas('township', function ($sub) use ($q) {
                        $sub->where('name_en', 'LIKE', "%{$q}%")
                            ->orWhere('name_my', 'LIKE', "%{$q}%");
                    })
                    ->orWhereHas('distinct', function ($sub) use ($q) {
                        $sub->where('name_en', 'LIKE', "%{$q}%")
                            ->orWhere('name_my', 'LIKE', "%{$q}%");
                    });
            })->get();
    }
}