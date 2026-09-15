<?php

namespace App\Interfaces;

interface ICommentRepository
{
    public function getAll($postId,$userId);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
}