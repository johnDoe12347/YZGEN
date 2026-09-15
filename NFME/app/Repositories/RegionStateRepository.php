<?php

namespace App\Repositories;

use App\Interfaces\RegionStateInterface;
use App\Models\RegionState;

class RegionStateRepository implements RegionStateInterface
{
     public function paginate($perPage = 10)
    {
        return RegionState::orderBy('order_no', 'asc')->paginate($perPage);
    }
    
    public function all()
    {
        return RegionState::orderBy('order_no', 'asc')->get();
    }

    public function find($id)
    {
        return RegionState::findOrFail($id);
    }

    public function create(array $data)
    {
        return RegionState::create([
            'region_state_name' => $data['region_state_name'],
            'order_no' => $data['order_no'],
        ]);
    }

    public function update($id, array $data)
    {
        $region = RegionState::findOrFail($id);
        $region->update([
            'region_state_name' => $data['region_state_name'],
            'order_no' => $data['order_no'],
        ]);
        return $region;
    }

    public function delete($id)
    {
        $region = RegionState::findOrFail($id);
        return $region->delete();
    }
}
