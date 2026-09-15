<?php

namespace App\Interfaces;

interface SchoolInfoInterface
{
    public function all();
    public function find($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function filterOrganizations($request);
    public function getinactiveSchool($request);
}
