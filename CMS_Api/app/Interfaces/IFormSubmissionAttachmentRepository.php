<?php

namespace App\Interfaces;

interface IFormSubmissionAttachmentRepository
{
    public function getAll($pageId =null);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
}