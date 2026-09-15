<?php

namespace App\Repositories;

use App\Models\City;
use App\Interfaces\CityInterface;

class CityRepository implements CityInterface
{
    public function paginate($perPage = 10)
    {
        return City::with('township')->orderBy('city_name', 'asc')->paginate($perPage);
    }
    
    public function all()
    {
        return City::with('township')->get();
    }

    public function find($id)
    {
        return City::with('township')->findOrFail($id);
    }

    public function create(array $data)
    {
        return City::create([
            'township_id' => $data['township_id'],
            'city_name' => $data['city_name'],
        ]);
    }
    public function getByTownship($township_id)
    {
        return City::where('township_id', $township_id)->get();
    }

    public function update($id, array $data)
    {
        $city = City::findOrFail($id);
        $city->update($data);
        return $city;
    }

    public function delete($id)
    {
        $city = City::findOrFail($id);
        return $city->delete();
    }
}
