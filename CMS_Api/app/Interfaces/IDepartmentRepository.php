<?php

namespace App\Interfaces;

interface IDepartmentRepository
{
    public function getAll();
    public function dropdownDepartment();
    public function getDepartmentByLng($lng);
    public function getById($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
}