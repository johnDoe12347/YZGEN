<?php

namespace App\Repositories;

use App\Models\SchoolLocation;
use App\Interfaces\SchoolLocationInterface;

class SchoolLocationRepository implements SchoolLocationInterface
{
    public function all()
    {
        return SchoolLocation::orderBy('id', 'desc')->get();
    }

    public function find($id)
    {
        return SchoolLocation::findOrFail($id);
    }

    public function create(array $data)
    {
        return SchoolLocation::create($data);
    }

    public function update($id, array $data)
    {
        $schoolLocation = SchoolLocation::findOrFail($id);

        $schoolLocation->update($data);

        return $schoolLocation;
    }

    public function delete($id)
    {
        $schoolLocation = SchoolLocation::findOrFail($id);

        return $schoolLocation->delete();
    }
}