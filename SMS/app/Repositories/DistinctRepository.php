<?php

namespace App\Repositories;

use App\Interfaces\DistinctInterface;
use App\Models\Distinct;

class DistinctRepository implements DistinctInterface
{
    public function paginate($perPage = 10)
    {
        return Distinct::with('regionState')->orderBy('order_no', 'asc')->paginate($perPage);
    }

    public function all()
    {
        return Distinct::with('regionState')->orderBy('order_no', 'asc')->get();
    }
    
    public function find($id)
    {
        return Distinct::findOrFail($id);
    }

    public function create(array $data)
    {
        return Distinct::create([
            'distinct_name' => $data['distinct_name'],
            'regions_state_id' => $data['regions_state_id'],
            'order_no' => $data['order_no'],
        ]);
    }

    public function getByRegion($region_id)
    {
        return Distinct::where('regions_state_id', $region_id)->get();
    }

    public function update($id, array $data)
    {
        $distinct = Distinct::findOrFail($id);
        $distinct->update([
            'distinct_name' => $data['distinct_name'],
            'regions_state_id' => $data['regions_state_id'],
            'order_no' => $data['order_no'],
        ]);
        return $distinct;
    }

    public function delete($id)
    {
        $distinct = Distinct::findOrFail($id);
        return $distinct->delete();
    }
}
