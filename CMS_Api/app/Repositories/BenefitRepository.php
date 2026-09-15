<?php

namespace App\Repositories;
use App\Interfaces\IBenefitRepository;
use App\Models\BenefitModel;

class BenefitRepository implements IBenefitRepository
{
    public function getAllBenefit($pageId = null)
    {
        return BenefitModel::where('is_delete', 0)->get();
    }

    public function dropdownBenefit()
    {
        return BenefitModel::where('is_delete', 0)
            ->select('id', 'title->en as display_title') 
            ->get()
            ->map(function ($item) {
                return [
                    'id' => $item->id,
                    'title' => $item->display_title 
                ];
            });
    }

    public function getBenefitById($id)
    {
        return BenefitModel::where('is_delete', 0)->find($id);
    }

    public function createBenefit(array $data)
    {
        return BenefitModel::create($data)->fresh();
    }

    public function updateBenefit($id, array $data)
    {
        $benefit = $this->getBenefitById($id);
        
        if ($benefit) {
            $benefit->update($data);
            return $benefit;
        }

        return null;
    }

    public function deleteBenefit($id)
    {
        $benefit = $this->getBenefitById($id);

        if ($benefit) {
            $benefit->is_delete = true;
            $benefit->deleted_at = now();
            $benefit->save();
        }

        return false;
    }

    public function getByLng($lng)
    {
        return BenefitModel::where('is_delete', 0)->get();
    }
}