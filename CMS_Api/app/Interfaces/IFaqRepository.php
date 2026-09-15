<?php

namespace App\Interfaces;

interface IFaqRepository
{
    public function getAll();
    public function dropdownFaq();
    public function getById($id);
    public function create(array $data);
    public function update($id,array $data);
    public function delete($id);
    public function getByLng($lng);
}