<?php

namespace App\Interfaces;

interface IDocumentRepository
{
    public function getAll($departmentId,$categoryId);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function getByLng($lng);
}