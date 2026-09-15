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
        return Distinct::with('regionState')
            ->join('regions_states', 'distincts.regions_state_id', '=', 'regions_states.id')
            ->orderBy('regions_states.order_no', 'asc')
            ->select('distincts.*')
            ->get();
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
            // 'order_no' => $data['order_no'],
            'order_no' => 0, 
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
            'order_no' => 0,
        ]);
        return $distinct;
    }

    public function delete($id)
    {
        $distinct = Distinct::findOrFail($id);
        return $distinct->delete();
    }

   public function filterRegions($request)
    {
        $query = Distinct::with(['regionState']);

        // Filter by region
        if ($request->filled('region')) {
            $query->where('regions_state_id', $request->region);
        }

        // Filter by search term (distinct name)
        if ($request->filled('search')) {
            $query->where('distinct_name', 'like', '%' . $request->search . '%');
        }

        return $query->orderBy('order_no', 'asc')
                    ->paginate(10)
                    ->appends($request->query());
    }

}
