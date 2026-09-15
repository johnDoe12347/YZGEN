<?php

namespace App\Repositories;

use App\Interfaces\SchoolAssetInterface;
use App\Models\SchoolAsset;

class SchoolAssetRepository implements SchoolAssetInterface
{
    public function paginate($perPage = 10)
    {
        return SchoolAsset::orderBy('asset_name', 'asc')->paginate($perPage);
    }
    
    public function all()
    {
        return SchoolAsset::all();
    }

    public function find($id)
    {
        return SchoolAsset::findOrFail($id);
    }

    public function create(array $data)
    {
        return SchoolAsset::create($data);
    }

    public function update($id, array $data)
    {
        $asset = SchoolAsset::findOrFail($id);
        $asset->update($data);
        return $asset;
    }

    public function delete($id)
    {
        $asset = SchoolAsset::findOrFail($id);
        return $asset->delete();
    }
}
