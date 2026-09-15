<?php

namespace App\Repositories;
use App\Interfaces\ICityRepository;
use App\Models\CityModel;

class CityRepository implements ICityRepository
{
    public function getAll()
    {
        return  CityModel::with('township')->where('is_delete',0)->get();
    }

    public function dropdownCity()
    {
        return CityModel::where('is_delete',0)->select('id','name_en','township_id')->get();
    }

    public function getById($id)
    {
        return CityModel::with('township')->find($id);
    }

    public function create(array $data)
    {
        return CityModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $city = CityModel::find($id);

        if (!$city) {
            return null;
        }

        $city->update($data);

        return $city;
    }

    public function delete($id)
    {
        $city = CityModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$city) {
           return [
                'success' => false,
                'message' => 'City not found.'
            ];
        }

        // Hard-delete any old soft-deleted rows with the same English name 
        // to clear the runway for this row's unique constraint.
        CityModel::where('name_en', $city->name_en)
            ->where('is_delete', 1)
            ->forceDelete(); // Or ->delete() if you aren't using Laravel's native SoftDeletes trait

        $city->is_delete = 1;
        $city->deleted_at = now();
        $city->save();

        return [
            'success' => true,
            'message' => 'City deleted successfully.'
        ];
    }
}