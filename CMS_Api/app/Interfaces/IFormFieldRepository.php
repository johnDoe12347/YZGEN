<?php

namespace App\Interfaces;

interface IFormFieldRepository
{
    public function getAll($pageId = null);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function getByLng($lng);
    public function getFormFieldByFormSchemaId($formSchemaId);
}