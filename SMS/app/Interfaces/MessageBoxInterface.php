<?php

namespace App\Interfaces;

interface MessageBoxInterface
{
    public function getAll($perPage = 10,$user = null,$request = null);
    public function getById($id);
    public function create(array $data);
    public function update($id,array $data);
    public function delete($id);
    public function markAsSeen($id);
}