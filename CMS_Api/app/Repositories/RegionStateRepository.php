<?php

namespace App\Repositories;
use App\Interfaces\IRegionStateRepository;
use App\Models\RegionStateModel;

class RegionStateRepository implements IRegionStateRepository
{
    public function getAll()
    {
        return RegionStateModel::where('is_delete', 0)
            ->orderBy('order_no', 'asc')
            ->get();
    }

    public function getById($id)
    {
        return RegionStateModel::where('is_delete', 0)
            ->find($id);
    }

    public function dropdownRegionState()
    {
        return RegionStateModel::where('is_delete',0)->select('id','name_en')->get();
    }

    public function create(array $data)
    {
        return RegionStateModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $model = RegionStateModel::where('is_delete', 0)->find($id);

        if (!$model) {
            return null;
        }

        $model->update($data);

        return $model;
    }

    public function delete($id)
    {
        $region = RegionStateModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$region) {
            return [
                'success' => false,
                'message' => 'Region/State not found.'
            ];
        }

        if ($region->distincts()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Region/State because it is referenced by distircts.'
            ];
        }

        // Hard-delete any old soft-deleted rows with the same English name 
        // to clear the runway for this row's unique constraint.
        RegionStateModel::where('name_en', $region->name_en)
            ->where('is_delete', 1)
            ->forceDelete(); // Or ->delete() if you aren't using Laravel's native SoftDeletes trait

        $region->is_delete = 1;
        $region->deleted_at = now();
        $region->save();

        return [
            'success' => true,
            'message' => 'Region/State deleted successfully.'
        ];
    }
    
}