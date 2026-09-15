<?php

namespace App\Interfaces;

interface ICategoryRepository
{
    public function getAll();
    public function getById($id);
    public function getByLang($lng);
    public function create(array $data);
    public function update($id,array $data);
    public function delete($id);
    public function getParentChild();
    public function getParentChildByLng($lng);
    public function dropdownCategory();
}