<?php

namespace App\Interfaces;

interface RoomAssetInterface
{
    // say the what we will do
    public function create(array $data);
    public function getByClassId($classId,$id);

    public function getAll();

    public function getById(int $id);

    public function update(int $id, array $data);

    public function delete(int $id);

    public function getItemsByHeaderId(int $headerId);

    public function getItemById(int $itemId);

    public function deleteItem(int $itemId);

    public function updateItem(int $itemId, array $data);

    public function getAssetReport($classId = null, $sectionId = null);

}
