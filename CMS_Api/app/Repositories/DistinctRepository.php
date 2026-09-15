<?php

namespace App\Repositories;
use App\Interfaces\IDistinctRepository;
use App\Models\DistinctModel;

class DistinctRepository implements IDistinctRepository
{
    public function getAll()
    {
        return DistinctModel::with('regionState')
            ->where('is_delete', 0)
            ->orderBy('order_no', 'asc')
            ->get();
    }

    public function dropdownDistinct()
    {
        return DistinctModel::where('is_delete',0)->select('id','name_en','regions_state_id')->get();
    }

    public function getById($id)
    {
        return DistinctModel::with('regionState')
            ->where('is_delete', 0)
            ->find($id);
    }

    public function create(array $data)
    {
        return DistinctModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $model = DistinctModel::find($id);

        if (!$model) {
            return null;
        }

        $model->update($data);

        return $model;
    }

    public function delete($id)
    {
        $distinct = DistinctModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$distinct) {
             return [
                'success' => false,
                'message' => 'District not found.'
            ];
        }

        if ($distinct->townships()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this district because it is referenced by townships.'
            ];
        }

        // Hard-delete any old soft-deleted rows with the same English name 
        // to clear the runway for this row's unique constraint.
        DistinctModel::where('name_en', $distinct->name_en)
            ->where('is_delete', 1)
            ->forceDelete(); // Or ->delete() if you aren't using Laravel's native SoftDeletes trait

        $distinct->is_delete = 1;
        $distinct->deleted_at = now();
        $distinct->save();

        return [
            'success' => true,
            'message' => 'District deleted successfully.'
        ];
    }
}