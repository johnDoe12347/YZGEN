<?php

namespace App\Interfaces;

interface IPostRepository
{
    public function find($id);
    public function findDetailById($id);
    public function all();
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function getByLng($lng);
    public function dropdownPost();
}