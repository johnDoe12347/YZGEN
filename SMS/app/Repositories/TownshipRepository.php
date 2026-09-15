<?php

namespace App\Repositories;

use App\Models\Township;
use App\Interfaces\TownshipInterface;

class TownshipRepository implements TownshipInterface
{
    public function paginate($perPage = 10)
    {
        return Township::with('distinct')->orderBy('township_name', 'asc')->paginate($perPage);
    }

    public function all()
    {
        return Township::with('distinct')->get();
    }

    public function find($id)
    {
        return Township::with('distinct')->findOrFail($id);
    }

    public function create(array $data)
    {
        return Township::create([
            'distinct_id' => $data['distinct_id'],
            'township_name' => $data['township_name'],
        ]);
    }
    public function getByDistinct($distinct_id)
    {
        return Township::where('distinct_id', $distinct_id)->get();
    }

    public function update($id, array $data)
    {
        $township = Township::findOrFail($id);
        $township->update($data);
        return $township;
    }

    public function delete($id)
    {
        $township = Township::findOrFail($id);
        return $township->delete();
    }
}
