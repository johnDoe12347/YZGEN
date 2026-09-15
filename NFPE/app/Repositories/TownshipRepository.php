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

    public function filterTownships($request)
{
    $query = Township::with(['distinct.regionState']);

    // Filter by region
    if ($request->filled('region')) {
        $query->whereHas('distinct', function ($q) use ($request) {
            $q->where('regions_state_id', $request->region);
        });
    }

    // Filter by distinct
    if ($request->filled('distinct')) {
        $query->where('distinct_id', $request->distinct);
    }

    // Search by township name
    if ($request->filled('search')) {
        $query->where('township_name', 'like', '%' . $request->search . '%');
    }

    return $query
        ->orderBy('township_name', 'asc')
        ->paginate(10)
        ->appends($request->query());
}

}
