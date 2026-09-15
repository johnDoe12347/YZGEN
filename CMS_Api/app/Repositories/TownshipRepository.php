<?php

namespace App\Repositories;
use App\Interfaces\ITownshipRepository;
use App\Models\TownshipModel;

class TownshipRepository implements ITownshipRepository
{
    public function getAll()
    {
        return TownshipModel::with('distinct')->where('is_delete', 0)->get();
    }

    public function dropdownTownship()
    {
        return TownshipModel::where('is_delete',0)->select('id','name_en','distinct_id')->get();
    }

    public function getById($id)
    {
        return TownshipModel::with('distinct')->where('is_delete', 0)->find($id);
    }

    public function create(array $data)
    {
        return TownshipModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $model = TownshipModel::find($id);

        if (!$model) {
            return null;
        }

        $model->update($data);

        return $model;
    }

    public function delete($id)
    {
        $township = TownshipModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$township) {
            return [
                'success' => false,
                'message' => 'Township not found.'
            ];
        }

        if ($township->cities()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this township because it is referenced by cities.'
            ];
        }

        // Hard-delete any old soft-deleted rows with the same English name 
        // to clear the runway for this row's unique constraint.
        TownshipModel::where('name_en', $township->name_en)
            ->where('is_delete', 1)
            ->forceDelete(); // Or ->delete() if you aren't using Laravel's native SoftDeletes trait


        $township->is_delete = 1;
        $township->deleted_at = now();
        $township->save();

        return [
            'success' => true,
            'message' => 'Township deleted successfully.'
        ];
    }
    
}