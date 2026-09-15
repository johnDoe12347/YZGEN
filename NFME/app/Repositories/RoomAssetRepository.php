<?php

namespace App\Repositories;

use App\Models\RoomAssetHeader;
use App\Models\RoomAssetItem;
use App\Interfaces\RoomAssetInterface;
use Illuminate\Support\Facades\DB;

class RoomAssetRepository implements RoomAssetInterface
{
    // now , we need to tell how to do in there  that we said in the interface
    public function create(array $data)
    {
        try {
            return DB::transaction(function () use ($data) {
                $headerData = $data;
                $itemsData = $data['items'] ?? [];
                unset($headerData['items']);

                // Create Room Assets
                $header = RoomAssetHeader::create($headerData);

                // Create related items
                foreach ($itemsData as $item) {
                    $header->items()->create($item);
                }
                return $header->load('items');
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to create Room Assets and Items. ' . $e->getMessage());
        }
    }

    public function getAll()
    {
        return RoomAssetHeader::with('items')->paginate(2);
    }

    public function paginate(int $perPage = 10)
    {
        return RoomAssetHeader::with('items', 'class', 'section')->paginate($perPage);
    }


    public function getById(int $id)
    {
        return RoomAssetHeader::with('items', 'class', 'section')->findOrFail($id);
    }

    public function update(int $id, array $data)
    {
        try {
            DB::transaction(function () use ($id, $data) {
                $header = RoomAssetHeader::findOrFail($id);
                $headerData = $data;
                $itemsData = $data['items'] ?? [];
                unset($headerData['items']);

                $header->update($headerData);

                // Optionally, delete old items and recreate, or update existing items
                $header->items()->delete();
                foreach ($itemsData as $item) {
                    $header->items()->create($item);
                }

                return $header->load('items');
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Room Assets and Items. ' . $e->getMessage());
        }
    }

    public function delete(int $id)
    {
        try {
            DB::transaction(function () use ($id) {
                $header = RoomAssetHeader::findOrFail($id);
                $header->items()->delete();
                return $header->delete();
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Room Assets and Items. ' . $e->getMessage());
        }
    }

    public function getItemsByHeaderId(int $headerId)
    {
        return RoomAssetItem::where('room_asset_header_id', $headerId)->get();
    }

    public function getItemById(int $itemId)
    {
        return RoomAssetItem::with('asset')->findOrFail($itemId);
    }

    public function updateItem(int $itemId, array $data)
    {
        $item = RoomAssetItem::findOrFail($itemId);
        $item->update($data);
        return $item;
    }

    public function deleteItem(int $itemId)
    {
        $item = RoomAssetItem::findOrFail($itemId);
        return $item->delete();
    }
    public function getByClassId($classId, $id)
    {
        $query = RoomAssetHeader::with('items', 'class', 'section');

        if ($classId !== null) {
            $query->where('class_id', $classId);
        }

        if ($id !== null) {
            $query->where('id', $id);
        }

        return $query->paginate(10);
    }

    public function getTotalAssetCostByGrade($classId = null, $onlyNullClass = false, $id = null)
    {
        if ($id == null) {
            $query = \DB::table('room_asset_items as i')
                ->join('room_asset_header as h', 'i.room_asset_header_id', '=', 'h.id')
                ->leftJoin('school_classes as c', 'h.class_id', '=', 'c.id')
                ->select(
                    'h.class_id',
                    'h.id',
                    \DB::raw("
                CASE 
                    WHEN h.class_id IS NULL THEN 'Administrator Use'
                    ELSE c.class_name
                END as class_name
            "),
                    \DB::raw('SUM(i.asset_cost * i.number_of_count) as total_cost')
                )
                ->groupBy('h.class_id', 'h.id', 'c.class_name', 'h.asset_header_name')
                ->orderBy('class_name');

            if ($onlyNullClass) {
                $query->whereNull('h.class_id');
            } elseif (!empty($classId)) {
                $query->where('h.class_id', $classId);
            }
            return $query->get();
        } else {
            return \DB::table('room_asset_items as i')
                ->join('room_asset_header as h', 'i.room_asset_header_id', '=', 'h.id')
                ->leftJoin('school_classes as c', 'h.class_id', '=', 'c.id')
                ->where('h.id', $id) // <-- make sure it's placed here
                ->select(
                    'h.id',
                    'h.class_id',
                    \DB::raw("
                CASE 
                    WHEN h.class_id IS NULL THEN h.asset_header_name
                    ELSE c.class_name
                END as class_name
            "),
                    \DB::raw('SUM(i.asset_cost * i.number_of_count) as total_cost')
                )
                ->groupBy('h.class_id', 'h.id', 'c.class_name', 'h.asset_header_name')
                ->orderBy('class_name')
                ->get();
        }
    }
}
