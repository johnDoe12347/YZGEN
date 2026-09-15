<?php

namespace App\Interfaces;

interface IFormSubmissionRepository
{
    public function getAll($formSchemaId = null);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
}